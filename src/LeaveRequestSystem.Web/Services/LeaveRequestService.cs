using LeaveRequestSystem.Web.Data;
using LeaveRequestSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestSystem.Web.Services;

public class LeaveRequestService
{
    private readonly ApplicationDbContext _dbContext;

    public LeaveRequestService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(bool Success, string? Error)> SubmitLeaveRequestAsync(
        int employeeId,
        DateOnly startDate,
        DateOnly endDate,
        LeaveType leaveType,
        string reason)
    {
        var normalizedReason = reason.Trim();

        if (string.IsNullOrWhiteSpace(normalizedReason))
        {
            return (false, "Reason is required.");
        }

        if (normalizedReason.Length > 500)
        {
            return (false, "Reason must not exceed 500 characters.");
        }

        if (endDate < startDate)
        {
            return (false, "End date must be on or after start date.");
        }

        if (startDate.Year != endDate.Year)
        {
            return (false, "Leave requests must be within a single calendar year.");
        }

        var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
        if (leaveType != LeaveType.Sick && startDate < currentDate)
        {
            return (false, "Only sick leave can be applied for past dates.");
        }

        var requestedDays = endDate.DayNumber - startDate.DayNumber + 1;

        var approvedDaysForType = await _dbContext.LeaveRequests
            .Where(request =>
                request.EmployeeId == employeeId &&
                request.Status == LeaveRequestStatus.Approved &&
                request.LeaveType == leaveType &&
                request.StartDate.Year == startDate.Year)
            .SumAsync(request => (int?)request.RequestedDays) ?? 0;

        var leaveTypeQuotaDays = LeaveQuotaPolicy.GetQuotaDays(leaveType);
        if (approvedDaysForType + requestedDays > leaveTypeQuotaDays)
        {
            return (false, $"{leaveType} leave quota exceeded. Used {approvedDaysForType} of {leaveTypeQuotaDays} days, requested {requestedDays} more.");
        }

        var hasOverlap = await _dbContext.LeaveRequests.AnyAsync(request =>
            request.EmployeeId == employeeId &&
            request.Status == LeaveRequestStatus.Approved &&
            request.StartDate <= endDate &&
            request.EndDate >= startDate);

        if (hasOverlap)
        {
            return (false, "Requested dates overlap with an existing approved leave request.");
        }

        var now = DateTime.UtcNow;

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employeeId,
            StartDate = startDate,
            EndDate = endDate,
            LeaveType = leaveType,
            Reason = normalizedReason,
            Status = LeaveRequestStatus.Pending,
            RequestedDays = requestedDays,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.LeaveRequests.Add(leaveRequest);
        await _dbContext.SaveChangesAsync();

        return (true, null);
    }

    public async Task<IReadOnlyList<LeaveRequest>> GetMyRequestsAsync(int employeeId, LeaveRequestStatus? status, int? year)
    {
        var query = _dbContext.LeaveRequests.AsNoTracking()
            .Where(request => request.EmployeeId == employeeId);

        if (status.HasValue)
        {
            query = query.Where(request => request.Status == status.Value);
        }

        if (year.HasValue)
        {
            query = query.Where(request => request.StartDate.Year == year.Value);
        }

        return await query
            .OrderByDescending(request => request.CreatedAt)
            .ToListAsync();
    }

    public async Task<(bool Success, string? Error)> CancelRequestAsync(int requestId, int employeeId)
    {
        var request = await _dbContext.LeaveRequests.FindAsync(requestId);
        if (request is null)
        {
            return (false, "Leave request not found.");
        }

        if (request.EmployeeId != employeeId)
        {
            return (false, "You can only cancel your own leave requests.");
        }

        if (request.Status != LeaveRequestStatus.Pending)
        {
            return (false, "Only pending leave requests can be cancelled.");
        }

        request.Status = LeaveRequestStatus.Cancelled;
        request.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        return (true, null);
    }
}
