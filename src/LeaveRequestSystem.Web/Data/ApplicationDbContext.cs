using LeaveRequestSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestSystem.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(user => user.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(user => user.Email)
                .HasMaxLength(256)
                .IsRequired();

            entity.HasIndex(user => user.Email)
                .IsUnique();

            entity.Property(user => user.Role)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(user => user.Manager)
                .WithMany(user => user.DirectReports)
                .HasForeignKey(user => user.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.Property(request => request.LeaveType)
                .HasConversion(
                    leaveType => leaveType.ToString(),
                    value => value == "Annual" ? LeaveType.Planned : Enum.Parse<LeaveType>(value))
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(request => request.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(request => request.Reason)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(request => request.DecisionNote)
                .HasMaxLength(500);

            entity.Property(request => request.CreatedAt)
                .IsRequired();

            entity.Property(request => request.UpdatedAt)
                .IsRequired();

            entity.HasOne(request => request.Employee)
                .WithMany(user => user.SubmittedLeaveRequests)
                .HasForeignKey(request => request.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(request => request.Approver)
                .WithMany(user => user.DecidedLeaveRequests)
                .HasForeignKey(request => request.ApproverId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveBalance>(entity =>
        {
            entity.HasIndex(balance => new { balance.EmployeeId, balance.Year })
                .IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_LeaveBalance_EntitlementDays", "[EntitlementDays] >= 0");
                t.HasCheckConstraint("CK_LeaveBalance_UsedDays", "[UsedDays] >= 0");
                t.HasCheckConstraint("CK_LeaveBalance_RemainingDays", "[RemainingDays] >= 0");
            });

            entity.HasOne(balance => balance.Employee)
                .WithMany(user => user.LeaveBalances)
                .HasForeignKey(balance => balance.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
