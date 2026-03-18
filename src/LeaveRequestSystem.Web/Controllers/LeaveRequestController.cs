using LeaveRequestSystem.Web.Models;
using LeaveRequestSystem.Web.Services;
using LeaveRequestSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LeaveRequestSystem.Web.Controllers;

public class LeaveRequestController : BaseController
{
    private readonly LeaveRequestService _leaveRequestService;

    public LeaveRequestController(CurrentUserService currentUserService, LeaveRequestService leaveRequestService)
        : base(currentUserService)
    {
        _leaveRequestService = leaveRequestService;
    }

    [HttpGet]
    public async Task<IActionResult> Apply()
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireEmployee(user);
        if (guard is not null)
        {
            return guard;
        }

        return View(new ApplyLeaveViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(ApplyLeaveViewModel model)
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireEmployee(user);
        if (guard is not null)
        {
            return guard;
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, error) = await _leaveRequestService.SubmitLeaveRequestAsync(
            user!.Id,
            model.StartDate!.Value,
            model.EndDate!.Value,
            model.LeaveType!.Value,
            model.Reason);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Unable to submit leave request.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Leave request submitted successfully.";
        return RedirectToAction(nameof(My));
    }

    [HttpGet]
    public async Task<IActionResult> My(LeaveRequestStatus? status, int? year)
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireEmployee(user);
        if (guard is not null)
        {
            return guard;
        }

        var requests = await _leaveRequestService.GetMyRequestsAsync(user!.Id, status, year);

        var model = new MyLeaveRequestsFilterViewModel
        {
            Status = status,
            Year = year,
            Requests = requests.Select(request => new LeaveRequestRowViewModel
            {
                Id = request.Id,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                LeaveType = request.LeaveType,
                Reason = request.Reason,
                Status = request.Status,
                RequestedDays = request.RequestedDays,
                CreatedAt = request.CreatedAt,
                DecisionNote = request.DecisionNote,
                DecisionAt = request.DecisionAt
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireEmployee(user);
        if (guard is not null)
        {
            return guard;
        }

        var (success, error) = await _leaveRequestService.CancelRequestAsync(id, user!.Id);
        if (!success)
        {
            TempData["ErrorMessage"] = error ?? "Unable to cancel leave request.";
        }
        else
        {
            TempData["SuccessMessage"] = "Leave request cancelled.";
        }

        return RedirectToAction(nameof(My));
    }
}
