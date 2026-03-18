using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LeaveRequestSystem.Web.Models;
using LeaveRequestSystem.Web.Services;

namespace LeaveRequestSystem.Web.Controllers;

public class HomeController : BaseController
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger, CurrentUserService currentUserService)
        : base(currentUserService)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return RedirectToAction("Index", "DemoLogin");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
