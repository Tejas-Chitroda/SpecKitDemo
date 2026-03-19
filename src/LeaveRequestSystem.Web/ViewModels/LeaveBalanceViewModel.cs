using LeaveRequestSystem.Web.Models;

namespace LeaveRequestSystem.Web.ViewModels;

public class LeaveBalanceViewModel
{
    public int SelectedYear { get; set; }

    public bool BalanceExists { get; set; }

    public int EntitlementDays { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays { get; set; }

    public IReadOnlyList<LeaveTypeUsageViewModel> LeaveTypeUsages { get; set; } = new List<LeaveTypeUsageViewModel>();
}

public class LeaveTypeUsageViewModel
{
    public LeaveType LeaveType { get; set; }

    public int QuotaDays { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays => Math.Max(0, QuotaDays - UsedDays);

    public double ConsumedPercentage => QuotaDays <= 0
        ? 0
        : Math.Min(100, UsedDays * 100.0 / QuotaDays);
}
