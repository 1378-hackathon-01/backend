using System.Globalization;

namespace Thon.Core.Models;

/// <summary>
/// Занятие в расписании группы.
/// </summary>
public class ScheduleLesson : BaseModel
{
    public Guid GroupId { get; }

    public Guid SubjectId { get; }

    public DayOfWeek DayOfWeek { get; }

    public TimeOnly StartTime { get; }

    public TimeOnly EndTime { get; }

    public WeekParity WeekParity { get; }

    public string? Room { get; init; }

    public string? Teacher { get; init; }

    public ScheduleLesson(
        Group group,
        Subject subject,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        WeekParity weekParity)
    {
        GroupId = group.Id;
        SubjectId = subject.Id;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        WeekParity = weekParity;
    }

    public ScheduleLesson(
        Guid id,
        Guid groupId,
        Guid subjectId,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        WeekParity weekParity,
        string? room,
        string? teacher,
        DateTime createdAtUtc,
        DateTime updatedAtUtc)
        : base(
            id: id,
            createdAtUtc: createdAtUtc,
            updatedAtUtc: updatedAtUtc)
    {
        GroupId = groupId;
        SubjectId = subjectId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        WeekParity = weekParity;
        Room = room;
        Teacher = teacher;
    }

    /// <summary>
    /// Чётность недели по ISO 8601 (неделя 1 — нечётная).
    /// </summary>
    public static WeekParity GetWeekParity(DateOnly date)
    {
        var week = ISOWeek.GetWeekOfYear(date.ToDateTime(TimeOnly.MinValue));
        return week % 2 == 0 ? WeekParity.Even : WeekParity.Odd;
    }

    /// <summary>
    /// Проходит ли занятие в указанную дату.
    /// </summary>
    public bool OccursOn(DateOnly date)
    {
        if (date.DayOfWeek != DayOfWeek)
            return false;

        return WeekParity == WeekParity.Every || WeekParity == GetWeekParity(date);
    }

    /// <summary>
    /// Пересекается ли занятие по времени с другим занятием той же группы.
    /// </summary>
    public bool OverlapsWith(ScheduleLesson other)
    {
        if (GroupId != other.GroupId || DayOfWeek != other.DayOfWeek)
            return false;

        var sameWeeks = WeekParity == WeekParity.Every
            || other.WeekParity == WeekParity.Every
            || WeekParity == other.WeekParity;

        return sameWeeks && StartTime < other.EndTime && other.StartTime < EndTime;
    }
}
