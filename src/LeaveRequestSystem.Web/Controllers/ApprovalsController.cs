using LeaveRequestSystem.Web.Services;
using LeaveRequestSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LeaveRequestSystem.Web.Controllers;

public class ApprovalsController : BaseController
{
    private readonly ApprovalService _approvalService;

    public ApprovalsController(CurrentUserService currentUserService, ApprovalService approvalService)
        : base(currentUserService)
    {
        _approvalService = approvalService;
    }

    [HttpGet]
    public async Task<IActionResult> Pending()
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireManager(user);
        if (guard is not null)
        {
            return guard;
        }

        var requests = await _approvalService.GetPendingRequestsForManagerAsync(user!.Id);

        var model = new PendingApprovalsViewModel
        {
            Requests = requests.Select(item => new PendingApprovalRowViewModel
            {
                Id = item.Id,
                EmployeeName = item.Employee.Name,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                LeaveType = item.LeaveType,
                Reason = item.Reason,
                RequestedDays = item.RequestedDays,
                CreatedAt = item.CreatedAt
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? decisionNote)
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireManager(user);
        if (guard is not null)
        {
            return guard;
        }

        var (success, error) = await _approvalService.ApproveRequestAsync(id, user!.Id, decisionNote);
        if (!success)
        {
            TempData["ErrorMessage"] = error ?? "Unable to approve leave request.";
        }
        else
        {
            TempData["SuccessMessage"] = "Leave request approved.";
        }

        return RedirectToAction(nameof(Pending));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? decisionNote)
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireManager(user);
        if (guard is not null)
        {
            return guard;
        }

        var (success, error) = await _approvalService.RejectRequestAsync(id, user!.Id, decisionNote ?? string.Empty);
        if (!success)
        {
            TempData["ErrorMessage"] = error ?? "Unable to reject leave request.";
        }
        else
        {
            TempData["SuccessMessage"] = "Leave request rejected.";
        }

        return RedirectToAction(nameof(Pending));
    }
}
