using LeaveRequestSystem.Web.Models;
using LeaveRequestSystem.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LeaveRequestSystem.Web.Controllers;

public abstract class BaseController : Controller
{
    protected readonly CurrentUserService CurrentUserService;

    protected BaseController(CurrentUserService currentUserService)
    {
        CurrentUserService = currentUserService;
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        ViewBag.CurrentUser = user;
        ViewBag.IsEmployee = user?.Role == UserRole.Employee;
        ViewBag.IsManager = user?.Role == UserRole.Manager;
        await next();
    }

    protected IActionResult? RequireEmployee(User? user)
    {
        if (user is null)
        {
            return RedirectToAction("Index", "DemoLogin");
        }

        if (user.Role != UserRole.Employee)
        {
            return StatusCode(403);
        }

        return null;
    }

    protected IActionResult? RequireManager(User? user)
    {
        if (user is null)
        {
            return RedirectToAction("Index", "DemoLogin");
        }

        if (user.Role != UserRole.Manager)
        {
            return StatusCode(403);
        }

        return null;
    }
}
