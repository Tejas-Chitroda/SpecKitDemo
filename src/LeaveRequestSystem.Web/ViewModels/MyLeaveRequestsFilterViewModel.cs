using LeaveRequestSystem.Web.Models;

namespace LeaveRequestSystem.Web.ViewModels;

public class MyLeaveRequestsFilterViewModel
{
    public LeaveRequestStatus? Status { get; set; }

    public int? Year { get; set; }

    public IEnumerable<LeaveRequestRowViewModel> Requests { get; set; } = Enumerable.Empty<LeaveRequestRowViewModel>();
}

public class LeaveRequestRowViewModel
{
    public int Id { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public LeaveType LeaveType { get; set; }

    public string Reason { get; set; } = string.Empty;

    public LeaveRequestStatus Status { get; set; }

    public int RequestedDays { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? DecisionNote { get; set; }

    public DateTime? DecisionAt { get; set; }
}
