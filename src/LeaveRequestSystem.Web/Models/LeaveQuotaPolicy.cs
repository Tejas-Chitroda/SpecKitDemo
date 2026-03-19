namespace LeaveRequestSystem.Web.Models;

public static class LeaveQuotaPolicy
{
    public const int SickLeaveQuotaDays = 5;
    public const int UnpaidLeaveQuotaDays = 20;
    public const int PlannedLeaveQuotaDays = 15;

    public static int GetQuotaDays(LeaveType leaveType)
    {
        return leaveType switch
        {
            LeaveType.Sick => SickLeaveQuotaDays,
            LeaveType.Unpaid => UnpaidLeaveQuotaDays,
            LeaveType.Planned => PlannedLeaveQuotaDays,
            _ => 0
        };
    }

    public static int TotalQuotaDays => SickLeaveQuotaDays + UnpaidLeaveQuotaDays + PlannedLeaveQuotaDays;
}
