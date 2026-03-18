using LeaveRequestSystem.Web.Models;

namespace LeaveRequestSystem.Web.ViewModels;

public class PendingApprovalsViewModel
{
    public IEnumerable<PendingApprovalRowViewModel> Requests { get; set; } = Enumerable.Empty<PendingApprovalRowViewModel>();
}

public class PendingApprovalRowViewModel
{
    public int Id { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public LeaveType LeaveType { get; set; }

    public string Reason { get; set; } = string.Empty;

    public int RequestedDays { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class DecisionViewModel
{
    public int RequestId { get; set; }

    public string? DecisionNote { get; set; }
}
