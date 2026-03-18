namespace LeaveRequestSystem.Web.Models;

public class LeaveRequest
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int? ApproverId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public LeaveType LeaveType { get; set; }

    public string Reason { get; set; } = string.Empty;

    public LeaveRequestStatus Status { get; set; }

    public int RequestedDays { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? DecisionNote { get; set; }

    public DateTime? DecisionAt { get; set; }

    public User Employee { get; set; } = null!;

    public User? Approver { get; set; }
}
