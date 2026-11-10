using Thon.Web.Exceptions;

namespace Thon.Web.Helpers;

/// <summary>
/// Перевод дня недели между .NET (0 — воскресенье) и ISO 8601 (1 — понедельник, 7 — воскресенье).
/// </summary>
public static class IsoDayOfWeek
{
    public static int From(DayOfWeek dayOfWeek) => dayOfWeek == DayOfWeek.Sunday ? 7 : (int)dayOfWeek;

    public static DayOfWeek To(int isoDayOfWeek)
    {
        if (isoDayOfWeek < 1 || isoDayOfWeek > 7)
            throw new ThonApiBadRequestException("Day of week must be in range 1..7!");

        return isoDayOfWeek == 7 ? DayOfWeek.Sunday : (DayOfWeek)isoDayOfWeek;
    }
}
