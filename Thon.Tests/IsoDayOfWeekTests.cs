using Thon.Web.Exceptions;
using Thon.Web.Helpers;

namespace Thon.Tests;

public class IsoDayOfWeekTests
{
    [Theory]
    [InlineData(DayOfWeek.Monday, 1)]
    [InlineData(DayOfWeek.Saturday, 6)]
    [InlineData(DayOfWeek.Sunday, 7)]
    public void From_And_To_AreSymmetric(DayOfWeek day, int iso)
    {
        Assert.Equal(iso, IsoDayOfWeek.From(day));
        Assert.Equal(day, IsoDayOfWeek.To(iso));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    [InlineData(-1)]
    public void To_OutOfRange_ThrowsBadRequest(int iso)
    {
        Assert.Throws<ThonApiBadRequestException>(() => IsoDayOfWeek.To(iso));
    }
}
