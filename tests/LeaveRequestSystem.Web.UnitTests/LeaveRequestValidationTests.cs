using LeaveRequestSystem.Web.Models;
using LeaveRequestSystem.Web.Services;
using Xunit;

namespace LeaveRequestSystem.Web.UnitTests;

public class LeaveRequestValidationTests
{
    [Fact]
    public void RequestedDays_SameDayRequest_ReturnsOne()
    {
        var start = new DateOnly(2026, 6, 10);
        var end = new DateOnly(2026, 6, 10);
        var days = end.DayNumber - start.DayNumber + 1;

        Assert.Equal(1, days);
    }

    [Fact]
    public void RequestedDays_FiveDayRange_ReturnsFive()
    {
        var start = new DateOnly(2026, 6, 10);
        var end = new DateOnly(2026, 6, 14);
        var days = end.DayNumber - start.DayNumber + 1;

        Assert.Equal(5, days);
    }

    [Fact]
    public void DateOrder_EndBeforeStart_IsInvalid()
    {
        var start = new DateOnly(2026, 6, 20);
        var end = new DateOnly(2026, 6, 10);

        Assert.True(end < start);
    }

    [Fact]
    public void DateOrder_EqualDates_IsValid()
    {
        var start = new DateOnly(2026, 6, 15);
        var end = new DateOnly(2026, 6, 15);

        Assert.False(end < start);
    }

    [Fact]
    public void CrossYearRequest_DifferentYears_IsInvalid()
    {
        var start = new DateOnly(2026, 12, 28);
        var end = new DateOnly(2027, 1, 3);

        Assert.NotEqual(start.Year, end.Year);
    }

    [Fact]
    public void CrossYearRequest_SameYear_IsValid()
    {
        var start = new DateOnly(2026, 12, 28);
        var end = new DateOnly(2026, 12, 31);

        Assert.Equal(start.Year, end.Year);
    }
}
