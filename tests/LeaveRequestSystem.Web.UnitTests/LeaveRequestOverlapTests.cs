using LeaveRequestSystem.Web.Models;
using Xunit;

namespace LeaveRequestSystem.Web.UnitTests;

public class LeaveRequestOverlapTests
{
    private static bool HasOverlap(DateOnly newStart, DateOnly newEnd, DateOnly existingStart, DateOnly existingEnd)
    {
        return existingStart <= newEnd && existingEnd >= newStart;
    }

    [Fact]
    public void Overlap_ExistingApprovedCoversNewRequest_IsOverlap()
    {
        var existingStart = new DateOnly(2026, 6, 10);
        var existingEnd = new DateOnly(2026, 6, 20);
        var newStart = new DateOnly(2026, 6, 15);
        var newEnd = new DateOnly(2026, 6, 18);

        Assert.True(HasOverlap(newStart, newEnd, existingStart, existingEnd));
    }

    [Fact]
    public void Overlap_AdjacentRequests_NoOverlap()
    {
        var existingStart = new DateOnly(2026, 6, 10);
        var existingEnd = new DateOnly(2026, 6, 15);
        var newStart = new DateOnly(2026, 6, 16);
        var newEnd = new DateOnly(2026, 6, 20);

        Assert.False(HasOverlap(newStart, newEnd, existingStart, existingEnd));
    }

    [Fact]
    public void Overlap_SameStartDay_IsOverlap()
    {
        var existingStart = new DateOnly(2026, 6, 10);
        var existingEnd = new DateOnly(2026, 6, 14);
        var newStart = new DateOnly(2026, 6, 10);
        var newEnd = new DateOnly(2026, 6, 11);

        Assert.True(HasOverlap(newStart, newEnd, existingStart, existingEnd));
    }

    [Fact]
    public void Overlap_NewRequestBeforeExisting_NoOverlap()
    {
        var existingStart = new DateOnly(2026, 6, 20);
        var existingEnd = new DateOnly(2026, 6, 25);
        var newStart = new DateOnly(2026, 6, 1);
        var newEnd = new DateOnly(2026, 6, 10);

        Assert.False(HasOverlap(newStart, newEnd, existingStart, existingEnd));
    }

    [Fact]
    public void Overlap_NewRequestAfterExisting_NoOverlap()
    {
        var existingStart = new DateOnly(2026, 6, 1);
        var existingEnd = new DateOnly(2026, 6, 10);
        var newStart = new DateOnly(2026, 6, 20);
        var newEnd = new DateOnly(2026, 6, 25);

        Assert.False(HasOverlap(newStart, newEnd, existingStart, existingEnd));
    }
}
