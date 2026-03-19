using LeaveRequestSystem.Web.Data;
using LeaveRequestSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestSystem.Web.Services;

public class ApprovalService
{
    private readonly ApplicationDbContext _dbContext;

    public ApprovalService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<LeaveRequest>> GetPendingRequestsForManagerAsync(int managerId)
    {
        return await _dbContext.LeaveRequests
            .AsNoTracking()
            .Include(request => request.Employee)
            .Where(request =>
                request.Status == LeaveRequestStatus.Pending &&
                request.Employee.ManagerId == managerId)
            .OrderBy(request => request.CreatedAt)
            .ToListAsync();
    }

    public async Task<(bool Success, string? Error)> ApproveRequestAsync(int requestId, int managerId, string? decisionNote)
    {
        var normalizedDecisionNote = string.IsNullOrWhiteSpace(decisionNote) ? null : decisionNote.Trim();

        if (normalizedDecisionNote is not null && normalizedDecisionNote.Length > 500)
        {
            return (false, "Decision note must not exceed 500 characters.");
        }

        var request = await _dbContext.LeaveRequests
            .Include(item => item.Employee)
            .FirstOrDefaultAsync(item => item.Id == requestId);

        if (request is null)
        {
            return (false, "Leave request not found.");
        }

        if (request.Status != LeaveRequestStatus.Pending)
        {
            return (false, "Only pending requests can be approved.");
        }

        if (request.Employee.ManagerId != managerId)
        {
            return (false, "You can only approve requests from your direct reports.");
        }

        var balance = await _dbContext.LeaveBalances.FirstOrDefaultAsync(item =>
            item.EmployeeId == request.EmployeeId &&
            item.Year == request.StartDate.Year);

        if (balance is null)
        {
            return (false, "No leave balance record found for the employee and year.");
        }

        if (balance.RemainingDays < request.RequestedDays)
        {
            return (false, $"Insufficient remaining leave balance. Requested {request.RequestedDays} days but only {balance.RemainingDays} remain.");
        }

        var approvedDaysForType = await _dbContext.LeaveRequests
            .Where(item =>
                item.EmployeeId == request.EmployeeId &&
                item.Status == LeaveRequestStatus.Approved &&
                item.LeaveType == request.LeaveType &&
                item.StartDate.Year == request.StartDate.Year)
            .SumAsync(item => (int?)item.RequestedDays) ?? 0;

        var leaveTypeQuotaDays = LeaveQuotaPolicy.GetQuotaDays(request.LeaveType);
        if (approvedDaysForType + request.RequestedDays > leaveTypeQuotaDays)
        {
            return (false, $"{request.LeaveType} leave quota exceeded. Used {approvedDaysForType} of {leaveTypeQuotaDays} days, requested {request.RequestedDays} more.");
        }

        var now = DateTime.UtcNow;

        request.Status = LeaveRequestStatus.Approved;
        request.ApproverId = managerId;
        request.DecisionAt = now;
        request.DecisionNote = normalizedDecisionNote;
        request.UpdatedAt = now;

        balance.UsedDays += request.RequestedDays;
        balance.RemainingDays -= request.RequestedDays;

        await _dbContext.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> RejectRequestAsync(int requestId, int managerId, string decisionNote)
    {
        var normalizedDecisionNote = decisionNote.Trim();

        if (string.IsNullOrWhiteSpace(normalizedDecisionNote))
        {
            return (false, "A rejection note is required.");
        }

        if (normalizedDecisionNote.Length > 500)
        {
            return (false, "Decision note must not exceed 500 characters.");
        }

        var request = await _dbContext.LeaveRequests
            .Include(item => item.Employee)
            .FirstOrDefaultAsync(item => item.Id == requestId);

        if (request is null)
        {
            return (false, "Leave request not found.");
        }

        if (request.Status != LeaveRequestStatus.Pending)
        {
            return (false, "Only pending requests can be rejected.");
        }

        if (request.Employee.ManagerId != managerId)
        {
            return (false, "You can only reject requests from your direct reports.");
        }

        var now = DateTime.UtcNow;

        request.Status = LeaveRequestStatus.Rejected;
        request.ApproverId = managerId;
        request.DecisionAt = now;
        request.DecisionNote = normalizedDecisionNote;
        request.UpdatedAt = now;

        await _dbContext.SaveChangesAsync();
        return (true, null);
    }
}
