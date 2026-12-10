using System.Globalization;

namespace Thon.Core.Models;

/// <summary>
/// Занятие в расписании группы.
/// </summary>
public class ScheduleLesson : BaseModel
{
    public Guid GroupId { get; }

    public Guid SubjectId { get; init; }

    public DayOfWeek DayOfWeek { get; init; }

    public TimeOnly StartTime { get; init; }

    public TimeOnly EndTime { get; init; }

    public WeekParity WeekParity { get; init; }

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

    /// <summary>
    /// Конструктор копирования: изменённые поля задаются через init.
    /// </summary>
    public ScheduleLesson(ScheduleLesson model) : base(model)
    {
        GroupId = model.GroupId;
        SubjectId = model.SubjectId;
        DayOfWeek = model.DayOfWeek;
        StartTime = model.StartTime;
        EndTime = model.EndTime;
        WeekParity = model.WeekParity;
        Room = model.Room;
        Teacher = model.Teacher;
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
    /// Занятие с тем же ID (старая версия редактируемого) пересечением не считается.
    /// </summary>
    public bool OverlapsWith(ScheduleLesson other)
    {
        if (Id == other.Id)
            return false;

        if (GroupId != other.GroupId || DayOfWeek != other.DayOfWeek)
            return false;

        var sameWeeks = WeekParity == WeekParity.Every
            || other.WeekParity == WeekParity.Every
            || WeekParity == other.WeekParity;

        return sameWeeks && StartTime < other.EndTime && other.StartTime < EndTime;
    }
}
