using LeaveRequestSystem.Web.Data;
using LeaveRequestSystem.Web.Models;
using LeaveRequestSystem.Web.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LeaveRequestSystem.Web.IntegrationTests;

public class SubmitApproveBalanceFlowTests
{
    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task SubmitThenApprove_BalanceUpdatedOnce()
    {
        using var dbContext = CreateDbContext();

        var manager = new User
        {
            Name = "Demo Manager",
            Email = "manager@demo.local",
            Role = UserRole.Manager,
            ManagerId = null
        };
        dbContext.Users.Add(manager);
        await dbContext.SaveChangesAsync();

        var employee = new User
        {
            Name = "Employee One",
            Email = "employee.one@demo.local",
            Role = UserRole.Employee,
            ManagerId = manager.Id
        };
        dbContext.Users.Add(employee);
        await dbContext.SaveChangesAsync();

        var balance = new LeaveBalance
        {
            EmployeeId = employee.Id,
            Year = 2026,
            EntitlementDays = 20,
            UsedDays = 0,
            RemainingDays = 20
        };
        dbContext.LeaveBalances.Add(balance);
        await dbContext.SaveChangesAsync();

        var leaveRequestService = new LeaveRequestService(dbContext);
        var (submitSuccess, submitError) = await leaveRequestService.SubmitLeaveRequestAsync(
            employee.Id,
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 5),
            LeaveType.Annual,
            "Summer break");

        Assert.True(submitSuccess, submitError);

        var submittedRequest = await dbContext.LeaveRequests
            .FirstOrDefaultAsync(req => req.EmployeeId == employee.Id);

        Assert.NotNull(submittedRequest);
        Assert.Equal(LeaveRequestStatus.Pending, submittedRequest!.Status);
        Assert.Equal(5, submittedRequest.RequestedDays);

        var approvalService = new ApprovalService(dbContext);
        var (approveSuccess, approveError) = await approvalService.ApproveRequestAsync(
            submittedRequest.Id,
            manager.Id,
            "Approved.");

        Assert.True(approveSuccess, approveError);

        var approvedRequest = await dbContext.LeaveRequests.FindAsync(submittedRequest.Id);
        Assert.Equal(LeaveRequestStatus.Approved, approvedRequest!.Status);
        Assert.Equal(manager.Id, approvedRequest.ApproverId);
        Assert.NotNull(approvedRequest.DecisionAt);

        var updatedBalance = await dbContext.LeaveBalances
            .FirstOrDefaultAsync(b => b.EmployeeId == employee.Id && b.Year == 2026);

        Assert.NotNull(updatedBalance);
        Assert.Equal(5, updatedBalance!.UsedDays);
        Assert.Equal(15, updatedBalance.RemainingDays);
    }

    [Fact]
    public async Task ApproveAlreadyApproved_DoesNotChangeBalance()
    {
        using var dbContext = CreateDbContext();

        var manager = new User
        {
            Name = "Demo Manager",
            Email = "mgr2@demo.local",
            Role = UserRole.Manager,
            ManagerId = null
        };
        dbContext.Users.Add(manager);
        await dbContext.SaveChangesAsync();

        var employee = new User
        {
            Name = "Employee Two",
            Email = "emp2@demo.local",
            Role = UserRole.Employee,
            ManagerId = manager.Id
        };
        dbContext.Users.Add(employee);
        await dbContext.SaveChangesAsync();

        var balance = new LeaveBalance
        {
            EmployeeId = employee.Id,
            Year = 2026,
            EntitlementDays = 20,
            UsedDays = 0,
            RemainingDays = 20
        };
        dbContext.LeaveBalances.Add(balance);
        await dbContext.SaveChangesAsync();

        var leaveRequestService = new LeaveRequestService(dbContext);
        await leaveRequestService.SubmitLeaveRequestAsync(
            employee.Id,
            new DateOnly(2026, 8, 1),
            new DateOnly(2026, 8, 3),
            LeaveType.Sick,
            "Sick leave");

        var request = await dbContext.LeaveRequests.FirstAsync(r => r.EmployeeId == employee.Id);

        var approvalService = new ApprovalService(dbContext);
        await approvalService.ApproveRequestAsync(request.Id, manager.Id, null);

        var (secondApprove, error) = await approvalService.ApproveRequestAsync(request.Id, manager.Id, null);
        Assert.False(secondApprove);

        var updatedBalance = await dbContext.LeaveBalances.FirstAsync(b => b.EmployeeId == employee.Id && b.Year == 2026);
        Assert.Equal(3, updatedBalance.UsedDays);
        Assert.Equal(17, updatedBalance.RemainingDays);
    }

    [Fact]
    public async Task RejectWithoutNote_Fails()
    {
        using var dbContext = CreateDbContext();

        var manager = new User
        {
            Name = "Demo Manager",
            Email = "mgr3@demo.local",
            Role = UserRole.Manager,
            ManagerId = null
        };
        dbContext.Users.Add(manager);
        await dbContext.SaveChangesAsync();

        var employee = new User
        {
            Name = "Employee Three",
            Email = "emp3@demo.local",
            Role = UserRole.Employee,
            ManagerId = manager.Id
        };
        dbContext.Users.Add(employee);
        await dbContext.SaveChangesAsync();

        var balance = new LeaveBalance
        {
            EmployeeId = employee.Id,
            Year = 2026,
            EntitlementDays = 20,
            UsedDays = 0,
            RemainingDays = 20
        };
        dbContext.LeaveBalances.Add(balance);
        await dbContext.SaveChangesAsync();

        var leaveRequestService = new LeaveRequestService(dbContext);
        await leaveRequestService.SubmitLeaveRequestAsync(
            employee.Id,
            new DateOnly(2026, 9, 1),
            new DateOnly(2026, 9, 5),
            LeaveType.Annual,
            "Vacation");

        var request = await dbContext.LeaveRequests.FirstAsync(r => r.EmployeeId == employee.Id);

        var approvalService = new ApprovalService(dbContext);
        var (success, error) = await approvalService.RejectRequestAsync(request.Id, manager.Id, string.Empty);

        Assert.False(success);
        Assert.NotNull(error);

        var updatedBalance = await dbContext.LeaveBalances.FirstAsync(b => b.EmployeeId == employee.Id && b.Year == 2026);
        Assert.Equal(0, updatedBalance.UsedDays);
        Assert.Equal(20, updatedBalance.RemainingDays);
    }
}
