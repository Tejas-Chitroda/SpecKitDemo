namespace LeaveRequestSystem.Web.ViewModels;

public class LeaveBalanceViewModel
{
    public int SelectedYear { get; set; }

    public bool BalanceExists { get; set; }

    public int EntitlementDays { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays { get; set; }
}
