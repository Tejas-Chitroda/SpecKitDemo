using LeaveRequestSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestSystem.Web.Data;

public static class SeedData
{
    public static async Task EnsureSeedDataAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();

        var manager = await dbContext.Users.FirstOrDefaultAsync(user => user.Email == "manager@demo.local");
        if (manager is null)
        {
            manager = new User
            {
                Name = "Demo Manager",
                Email = "manager@demo.local",
                Role = UserRole.Manager,
                ManagerId = null
            };

            dbContext.Users.Add(manager);
            await dbContext.SaveChangesAsync();
        }

        var employeeA = await EnsureEmployeeAsync(dbContext, "employee.one@demo.local", "Employee One", manager.Id);
        var employeeB = await EnsureEmployeeAsync(dbContext, "employee.two@demo.local", "Employee Two", manager.Id);

        var currentYear = DateTime.UtcNow.Year;
        await EnsureBalanceAsync(dbContext, employeeA.Id, currentYear);
        await EnsureBalanceAsync(dbContext, employeeB.Id, currentYear);

        await dbContext.SaveChangesAsync();
    }

    private static async Task<User> EnsureEmployeeAsync(
        ApplicationDbContext dbContext,
        string email,
        string name,
        int managerId)
    {
        var employee = await dbContext.Users.FirstOrDefaultAsync(user => user.Email == email);
        if (employee is null)
        {
            employee = new User
            {
                Name = name,
                Email = email,
                Role = UserRole.Employee,
                ManagerId = managerId
            };

            dbContext.Users.Add(employee);
            await dbContext.SaveChangesAsync();
            return employee;
        }

        employee.Name = name;
        employee.Role = UserRole.Employee;
        employee.ManagerId = managerId;

        return employee;
    }

    private static async Task EnsureBalanceAsync(ApplicationDbContext dbContext, int employeeId, int year)
    {
        var balance = await dbContext.LeaveBalances.FirstOrDefaultAsync(item => item.EmployeeId == employeeId && item.Year == year);
        var totalQuotaDays = LeaveQuotaPolicy.TotalQuotaDays;

        if (balance is null)
        {
            dbContext.LeaveBalances.Add(new LeaveBalance
            {
                EmployeeId = employeeId,
                Year = year,
                EntitlementDays = totalQuotaDays,
                UsedDays = 0,
                RemainingDays = totalQuotaDays
            });

            return;
        }

        if (balance.EntitlementDays != totalQuotaDays)
        {
            balance.EntitlementDays = totalQuotaDays;
        }

        if (balance.UsedDays > balance.EntitlementDays)
        {
            balance.UsedDays = balance.EntitlementDays;
        }

        balance.RemainingDays = Math.Max(0, balance.EntitlementDays - balance.UsedDays);
    }
}
