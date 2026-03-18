using LeaveRequestSystem.Web.Data;
using LeaveRequestSystem.Web.Models;
using LeaveRequestSystem.Web.Services;
using LeaveRequestSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestSystem.Web.Controllers;

public class DemoLoginController : BaseController
{
    private readonly ApplicationDbContext _dbContext;

    public DemoLoginController(ApplicationDbContext dbContext, CurrentUserService currentUserService)
        : base(currentUserService)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        return View(await BuildViewModelAsync(CurrentUserService.GetActiveUserId()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActAs([FromForm] int? selectedUserId)
    {
        if (!selectedUserId.HasValue)
        {
            ModelState.AddModelError(string.Empty, "Please select a user.");
            return View("Index", await BuildViewModelAsync());
        }

        var user = await _dbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == selectedUserId.Value);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid user selection.");
            return View("Index", await BuildViewModelAsync());
        }

        CurrentUserService.SetActiveUser(user.Id);

        return user.Role == UserRole.Manager
            ? RedirectToAction("Pending", "Approvals")
            : RedirectToAction("My", "LeaveRequest");
    }

    public IActionResult Logout()
    {
        CurrentUserService.ClearActiveUser();
        return RedirectToAction(nameof(Index));
    }

    private async Task<DemoLoginViewModel> BuildViewModelAsync(int? selectedUserId = null)
    {
        var users = await _dbContext.Users.AsNoTracking()
            .OrderBy(user => user.Role)
            .ThenBy(user => user.Name)
            .Select(user => new DemoUserOption
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            })
            .ToListAsync();

        return new DemoLoginViewModel
        {
            SelectedUserId = selectedUserId,
            Users = users
        };
    }
}
