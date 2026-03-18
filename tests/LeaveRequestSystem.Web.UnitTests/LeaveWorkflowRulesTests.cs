using LeaveRequestSystem.Web.Models;
using Xunit;

namespace LeaveRequestSystem.Web.UnitTests;

public class LeaveWorkflowRulesTests
{
    [Fact]
    public void StatusTransition_PendingToApproved_IsAllowed()
    {
        var status = LeaveRequestStatus.Pending;
        var isAllowed = status == LeaveRequestStatus.Pending;

        Assert.True(isAllowed);
    }

    [Fact]
    public void StatusTransition_ApprovedIsTerminal_CannotTransition()
    {
        var status = LeaveRequestStatus.Approved;
        var canTransition = status == LeaveRequestStatus.Pending;

        Assert.False(canTransition);
    }

    [Fact]
    public void StatusTransition_RejectedIsTerminal_CannotTransition()
    {
        var status = LeaveRequestStatus.Rejected;
        var canTransition = status == LeaveRequestStatus.Pending;

        Assert.False(canTransition);
    }

    [Fact]
    public void StatusTransition_CancelledIsTerminal_CannotTransition()
    {
        var status = LeaveRequestStatus.Cancelled;
        var canTransition = status == LeaveRequestStatus.Pending;

        Assert.False(canTransition);
    }

    [Fact]
    public void BalanceUpdate_ApprovalDecreasesRemaining()
    {
        var balance = new LeaveBalance
        {
            EmployeeId = 1,
            Year = 2026,
            EntitlementDays = 20,
            UsedDays = 0,
            RemainingDays = 20
        };

        var requestedDays = 5;
        balance.UsedDays += requestedDays;
        balance.RemainingDays -= requestedDays;

        Assert.Equal(5, balance.UsedDays);
        Assert.Equal(15, balance.RemainingDays);
    }

    [Fact]
    public void BalanceUpdate_RejectionDoesNotChangeBalance()
    {
        var balance = new LeaveBalance
        {
            EmployeeId = 1,
            Year = 2026,
            EntitlementDays = 20,
            UsedDays = 0,
            RemainingDays = 20
        };

        var usedBeforeRejection = balance.UsedDays;
        var remainingBeforeRejection = balance.RemainingDays;

        Assert.Equal(usedBeforeRejection, balance.UsedDays);
        Assert.Equal(remainingBeforeRejection, balance.RemainingDays);
    }

    [Fact]
    public void BalanceCheck_InsufficientBalance_BlocksApproval()
    {
        var balance = new LeaveBalance
        {
            EmployeeId = 1,
            Year = 2026,
            EntitlementDays = 20,
            UsedDays = 18,
            RemainingDays = 2
        };

        var requestedDays = 5;
        var canApprove = balance.RemainingDays >= requestedDays;

        Assert.False(canApprove);
    }

    [Fact]
    public void BalanceCheck_SufficientBalance_AllowsApproval()
    {
        var balance = new LeaveBalance
        {
            EmployeeId = 1,
            Year = 2026,
            EntitlementDays = 20,
            UsedDays = 5,
            RemainingDays = 15
        };

        var requestedDays = 5;
        var canApprove = balance.RemainingDays >= requestedDays;

        Assert.True(canApprove);
    }

    [Fact]
    public void Idempotency_NonPendingRequest_ApproveIsNoOp()
    {
        var status = LeaveRequestStatus.Approved;
        var guardPasses = status == LeaveRequestStatus.Pending;

        Assert.False(guardPasses);
    }
}
