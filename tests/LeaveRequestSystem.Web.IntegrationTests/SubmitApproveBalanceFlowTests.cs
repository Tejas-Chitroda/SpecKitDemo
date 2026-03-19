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
            LeaveType.Planned,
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
            LeaveType.Planned,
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

    [Fact]
    public async Task SubmitPlannedLeaveInPast_Fails()
    {
        using var dbContext = CreateDbContext();

        var employee = new User
        {
            Name = "Employee Four",
            Email = "emp4@demo.local",
            Role = UserRole.Employee,
            ManagerId = null
        };
        dbContext.Users.Add(employee);
        await dbContext.SaveChangesAsync();

        var leaveRequestService = new LeaveRequestService(dbContext);
        var pastDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);

        var (success, error) = await leaveRequestService.SubmitLeaveRequestAsync(
            employee.Id,
            pastDate,
            pastDate,
            LeaveType.Planned,
            "Planned leave in the past");

        Assert.False(success);
        Assert.Equal("Only sick leave can be applied for past dates.", error);
        Assert.False(await dbContext.LeaveRequests.AnyAsync());
    }

    [Fact]
    public async Task SubmitSickLeaveInPast_Succeeds()
    {
        using var dbContext = CreateDbContext();

        var employee = new User
        {
            Name = "Employee Five",
            Email = "emp5@demo.local",
            Role = UserRole.Employee,
            ManagerId = null
        };
        dbContext.Users.Add(employee);
        await dbContext.SaveChangesAsync();

        var leaveRequestService = new LeaveRequestService(dbContext);
        var pastDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);

        var (success, error) = await leaveRequestService.SubmitLeaveRequestAsync(
            employee.Id,
            pastDate,
            pastDate,
            LeaveType.Sick,
            "Sick leave in the past");

        Assert.True(success, error);

        var submittedRequest = await dbContext.LeaveRequests.FirstOrDefaultAsync(request => request.EmployeeId == employee.Id);
        Assert.NotNull(submittedRequest);
        Assert.Equal(LeaveType.Sick, submittedRequest!.LeaveType);
        Assert.Equal(pastDate, submittedRequest.StartDate);
        Assert.Equal(LeaveRequestStatus.Pending, submittedRequest.Status);
    }

    [Fact]
    public async Task SubmitPlannedLeaveBeyondQuota_Fails()
    {
        using var dbContext = CreateDbContext();

        var employee = new User
        {
            Name = "Employee Six",
            Email = "emp6@demo.local",
            Role = UserRole.Employee,
            ManagerId = null
        };
        dbContext.Users.Add(employee);
        await dbContext.SaveChangesAsync();

        var year = DateTime.UtcNow.Year;
        dbContext.LeaveRequests.Add(new LeaveRequest
        {
            EmployeeId = employee.Id,
            StartDate = new DateOnly(year, 1, 1),
            EndDate = new DateOnly(year, 1, 15),
            LeaveType = LeaveType.Planned,
            Reason = "Used planned leave",
            Status = LeaveRequestStatus.Approved,
            RequestedDays = 15,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await dbContext.SaveChangesAsync();

        var requestDate = new DateOnly(year, 12, 31);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (requestDate < today)
        {
            requestDate = today;
        }

        var leaveRequestService = new LeaveRequestService(dbContext);
        var (success, error) = await leaveRequestService.SubmitLeaveRequestAsync(
            employee.Id,
            requestDate,
            requestDate,
            LeaveType.Planned,
            "One more planned leave day");

        Assert.False(success);
        Assert.Contains("quota exceeded", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ApproveSickLeaveBeyondQuota_Fails()
    {
        using var dbContext = CreateDbContext();

        var manager = new User
        {
            Name = "Demo Manager",
            Email = "mgr4@demo.local",
            Role = UserRole.Manager,
            ManagerId = null
        };
        dbContext.Users.Add(manager);
        await dbContext.SaveChangesAsync();

        var employee = new User
        {
            Name = "Employee Seven",
            Email = "emp7@demo.local",
            Role = UserRole.Employee,
            ManagerId = manager.Id
        };
        dbContext.Users.Add(employee);
        await dbContext.SaveChangesAsync();

        var year = DateTime.UtcNow.Year;

        dbContext.LeaveBalances.Add(new LeaveBalance
        {
            EmployeeId = employee.Id,
            Year = year,
            EntitlementDays = LeaveQuotaPolicy.TotalQuotaDays,
            UsedDays = 5,
            RemainingDays = LeaveQuotaPolicy.TotalQuotaDays - 5
        });

        dbContext.LeaveRequests.Add(new LeaveRequest
        {
            EmployeeId = employee.Id,
            StartDate = new DateOnly(year, 1, 1),
            EndDate = new DateOnly(year, 1, 5),
            LeaveType = LeaveType.Sick,
            Reason = "Used sick leave",
            Status = LeaveRequestStatus.Approved,
            RequestedDays = 5,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            ApproverId = manager.Id,
            DecisionAt = DateTime.UtcNow,
            DecisionNote = "Approved"
        });

        var pendingDate = new DateOnly(year, 12, 31);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (pendingDate < today)
        {
            pendingDate = today;
        }

        var pendingRequest = new LeaveRequest
        {
            EmployeeId = employee.Id,
            StartDate = pendingDate,
            EndDate = pendingDate,
            LeaveType = LeaveType.Sick,
            Reason = "Need one more sick day",
            Status = LeaveRequestStatus.Pending,
            RequestedDays = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        dbContext.LeaveRequests.Add(pendingRequest);
        await dbContext.SaveChangesAsync();

        var approvalService = new ApprovalService(dbContext);
        var (success, error) = await approvalService.ApproveRequestAsync(pendingRequest.Id, manager.Id, null);

        Assert.False(success);
        Assert.Contains("quota exceeded", error, StringComparison.OrdinalIgnoreCase);

        var reloadedRequest = await dbContext.LeaveRequests.FindAsync(pendingRequest.Id);
        Assert.Equal(LeaveRequestStatus.Pending, reloadedRequest!.Status);
    }
}
