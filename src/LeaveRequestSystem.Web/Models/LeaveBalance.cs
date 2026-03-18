namespace LeaveRequestSystem.Web.Models;

public class LeaveBalance
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int Year { get; set; }

    public int EntitlementDays { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays { get; set; }

    public User Employee { get; set; } = null!;
}
