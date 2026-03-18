namespace LeaveRequestSystem.Web.Models;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public int? ManagerId { get; set; }

    public User? Manager { get; set; }

    public ICollection<User> DirectReports { get; set; } = new List<User>();

    public ICollection<LeaveRequest> SubmittedLeaveRequests { get; set; } = new List<LeaveRequest>();

    public ICollection<LeaveRequest> DecidedLeaveRequests { get; set; } = new List<LeaveRequest>();

    public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
}
