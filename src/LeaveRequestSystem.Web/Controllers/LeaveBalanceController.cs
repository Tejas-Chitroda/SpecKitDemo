using LeaveRequestSystem.Web.Data;
using LeaveRequestSystem.Web.Models;
using LeaveRequestSystem.Web.Services;
using LeaveRequestSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestSystem.Web.Controllers;

public class LeaveBalanceController : BaseController
{
    private readonly ApplicationDbContext _dbContext;

    public LeaveBalanceController(CurrentUserService currentUserService, ApplicationDbContext dbContext)
        : base(currentUserService)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> My(int? year)
    {
        var user = await CurrentUserService.GetCurrentUserAsync();
        var guard = RequireEmployee(user);
        if (guard is not null)
        {
            return guard;
        }

        var selectedYear = year ?? DateTime.UtcNow.Year;

        var leaveUsageByType = await _dbContext.LeaveRequests.AsNoTracking()
            .Where(request =>
                request.EmployeeId == user!.Id &&
                request.Status == LeaveRequestStatus.Approved &&
                request.StartDate.Year == selectedYear)
            .GroupBy(request => request.LeaveType)
            .Select(group => new
            {
                LeaveType = group.Key,
                UsedDays = group.Sum(request => request.RequestedDays)
            })
            .ToDictionaryAsync(item => item.LeaveType, item => item.UsedDays);

        var leaveTypeUsages = Enum.GetValues<LeaveType>()
            .Select(leaveType =>
            {
                var usedDays = leaveUsageByType.TryGetValue(leaveType, out var value) ? value : 0;
                var quotaDays = LeaveQuotaPolicy.GetQuotaDays(leaveType);

                return new LeaveTypeUsageViewModel
                {
                    LeaveType = leaveType,
                    QuotaDays = quotaDays,
                    UsedDays = usedDays
                };
            })
            .ToList();

        var entitlementDays = LeaveQuotaPolicy.TotalQuotaDays;
        var usedDaysTotal = leaveTypeUsages.Sum(item => item.UsedDays);
        var remainingDaysTotal = Math.Max(0, entitlementDays - usedDaysTotal);

        var model = new LeaveBalanceViewModel
        {
            SelectedYear = selectedYear,
            BalanceExists = true,
            EntitlementDays = entitlementDays,
            UsedDays = usedDaysTotal,
            RemainingDays = remainingDaysTotal,
            LeaveTypeUsages = leaveTypeUsages
        };

        return View(model);
    }
}
