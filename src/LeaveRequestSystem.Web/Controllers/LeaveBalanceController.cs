using LeaveRequestSystem.Web.Data;
using LeaveRequestSystem.Web.Models;
using LeaveRequestSystem.Web.Services;
using LeaveRequestSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestSystem.Web.Controllers;

public class LeaveBalanceController : BaseController
{
    private readonly ApplicationDbContext _dbContext;

    public LeaveBalanceController(CurrentUserService currentUserService, ApplicationDbContext dbContext)
        : base(currentUserService)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> My(int? year)
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireEmployee(user);
        if (guard is not null)
        {
            return guard;
        }

        var selectedYear = year ?? DateTime.UtcNow.Year;

        var balance = await _dbContext.LeaveBalances.AsNoTracking()
            .FirstOrDefaultAsync(item => item.EmployeeId == user!.Id && item.Year == selectedYear);

        var model = new LeaveBalanceViewModel
        {
            SelectedYear = selectedYear,
            BalanceExists = balance is not null,
            EntitlementDays = balance?.EntitlementDays ?? 0,
            UsedDays = balance?.UsedDays ?? 0,
            RemainingDays = balance?.RemainingDays ?? 0
        };

        return View(model);
    }
}
