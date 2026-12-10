using Thon.Core.Models;

namespace Thon.Tests;

public class ScheduleLessonTests
{
    private static readonly Guid GroupId = Guid.NewGuid();

    private static ScheduleLesson Lesson(
        DayOfWeek day,
        string start,
        string end,
        WeekParity parity = WeekParity.Every,
        Guid? groupId = null)
    {
        return new ScheduleLesson(
            id: Guid.NewGuid(),
            groupId: groupId ?? GroupId,
            subjectId: Guid.NewGuid(),
            dayOfWeek: day,
            startTime: TimeOnly.Parse(start),
            endTime: TimeOnly.Parse(end),
            weekParity: parity,
            room: null,
            teacher: null,
            createdAtUtc: DateTime.UtcNow,
            updatedAtUtc: DateTime.UtcNow);
    }

    [Theory]
    [InlineData("2025-01-01", WeekParity.Odd)]   // ISO-неделя 1
    [InlineData("2025-11-17", WeekParity.Odd)]   // ISO-неделя 47
    [InlineData("2025-11-10", WeekParity.Even)]  // ISO-неделя 46
    [InlineData("2025-11-03", WeekParity.Odd)]   // ISO-неделя 45
    public void GetWeekParity_ReturnsParityOfIsoWeek(string date, WeekParity expected)
    {
        Assert.Equal(expected, ScheduleLesson.GetWeekParity(DateOnly.Parse(date)));
    }

    [Fact]
    public void OccursOn_EveryWeek_MatchesOnlyItsDayOfWeek()
    {
        var lesson = Lesson(DayOfWeek.Monday, "09:00", "10:30");

        Assert.True(lesson.OccursOn(new DateOnly(2025, 11, 3)));   // пн, нечётная
        Assert.True(lesson.OccursOn(new DateOnly(2025, 11, 10)));  // пн, чётная
        Assert.False(lesson.OccursOn(new DateOnly(2025, 11, 4)));  // вт
    }

    [Fact]
    public void OccursOn_OddWeek_SkipsEvenWeeks()
    {
        var lesson = Lesson(DayOfWeek.Monday, "09:00", "10:30", WeekParity.Odd);

        Assert.True(lesson.OccursOn(new DateOnly(2025, 11, 3)));
        Assert.False(lesson.OccursOn(new DateOnly(2025, 11, 10)));
    }

    [Theory]
    [InlineData("09:00", "10:30", "10:00", "11:00", true)]   // частичное пересечение
    [InlineData("09:00", "10:30", "09:30", "10:00", true)]   // вложенное занятие
    [InlineData("09:00", "10:30", "10:30", "12:00", false)]  // встык — не пересечение
    [InlineData("09:00", "10:30", "11:00", "12:30", false)]
    public void OverlapsWith_ComparesTimeRanges(string start1, string end1, string start2, string end2, bool expected)
    {
        var first = Lesson(DayOfWeek.Monday, start1, end1);
        var second = Lesson(DayOfWeek.Monday, start2, end2);

        Assert.Equal(expected, first.OverlapsWith(second));
        Assert.Equal(expected, second.OverlapsWith(first));
    }

    [Fact]
    public void OverlapsWith_DifferentDayOrGroup_IsFalse()
    {
        var lesson = Lesson(DayOfWeek.Monday, "09:00", "10:30");

        Assert.False(lesson.OverlapsWith(Lesson(DayOfWeek.Tuesday, "09:00", "10:30")));
        Assert.False(lesson.OverlapsWith(Lesson(DayOfWeek.Monday, "09:00", "10:30", groupId: Guid.NewGuid())));
    }

    [Theory]
    [InlineData(WeekParity.Odd, WeekParity.Even, false)]
    [InlineData(WeekParity.Odd, WeekParity.Odd, true)]
    [InlineData(WeekParity.Every, WeekParity.Even, true)]
    public void OverlapsWith_TakesWeekParityIntoAccount(WeekParity first, WeekParity second, bool expected)
    {
        var a = Lesson(DayOfWeek.Monday, "09:00", "10:30", first);
        var b = Lesson(DayOfWeek.Monday, "09:00", "10:30", second);

        Assert.Equal(expected, a.OverlapsWith(b));
    }

    [Fact]
    public void OverlapsWith_SameLessonAfterEdit_IsFalse()
    {
        var lesson = Lesson(DayOfWeek.Monday, "09:00", "10:30");
        var moved = new ScheduleLesson(lesson) { StartTime = TimeOnly.Parse("09:30"), EndTime = TimeOnly.Parse("11:00") };

        Assert.False(moved.OverlapsWith(lesson));
    }

    [Fact]
    public void CopyConstructor_KeepsIdAndUnchangedFields()
    {
        var lesson = new ScheduleLesson(Lesson(DayOfWeek.Tuesday, "09:00", "10:30", WeekParity.Odd)) { Room = "305" };
        var edited = new ScheduleLesson(lesson) { DayOfWeek = DayOfWeek.Friday };

        Assert.Equal(lesson.Id, edited.Id);
        Assert.Equal(lesson.CreatedAtUtc, edited.CreatedAtUtc);
        Assert.Equal(DayOfWeek.Friday, edited.DayOfWeek);
        Assert.Equal(lesson.StartTime, edited.StartTime);
        Assert.Equal(WeekParity.Odd, edited.WeekParity);
        Assert.Equal("305", edited.Room);
    }
}
