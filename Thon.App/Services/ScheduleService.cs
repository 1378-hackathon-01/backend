using Thon.App.Exceptions;
using Thon.Core.Models;
using Thon.Storage;

namespace Thon.App.Services;

public class ScheduleService(StorageService storage, SubjectService subjectService)
{
    public async Task<IReadOnlyList<ScheduleLesson>> Get(
        Group group,
        CancellationToken cancellationToken = default)
    {
        ThonArgumentException.ThrowIfNull(group);

        return await storage.ScheduleLessons
            .Get(
                group: group,
                cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<ScheduleLesson>> Get(
        Group group,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var lessons = await Get(group, cancellationToken);

        return lessons
            .Where(x => x.OccursOn(date))
            .ToList();
    }

    public async Task<ScheduleLesson?> Get(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await storage.ScheduleLessons
            .Get(
                id: id,
                cancellationToken: cancellationToken);
    }

    public async Task<ScheduleLesson> Create(
        Group group,
        Subject subject,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        WeekParity weekParity = WeekParity.Every,
        string? room = null,
        string? teacher = null,
        CancellationToken cancellationToken = default)
    {
        ThonArgumentException.ThrowIfNull(group);
        ThonArgumentException.ThrowIfNull(subject);

        var lesson = new ScheduleLesson(
            group: group,
            subject: subject,
            dayOfWeek: dayOfWeek,
            startTime: startTime,
            endTime: endTime,
            weekParity: weekParity)
        {
            Room = NormalizeText(room),
            Teacher = NormalizeText(teacher),
        };

        await Validate(group, subject, lesson, cancellationToken);

        await storage.ScheduleLessons
            .Insert(
                lesson: lesson,
                cancellationToken: cancellationToken);

        return lesson;
    }

    /// <summary>
    /// Полностью заменяет поля занятия (PUT); группа и ID не меняются.
    /// </summary>
    public async Task<ScheduleLesson> Update(
        ScheduleLesson lesson,
        Group group,
        Subject subject,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        WeekParity weekParity = WeekParity.Every,
        string? room = null,
        string? teacher = null,
        CancellationToken cancellationToken = default)
    {
        ThonArgumentException.ThrowIfNull(lesson);
        ThonArgumentException.ThrowIfNull(group);
        ThonArgumentException.ThrowIfNull(subject);
        ThonArgumentException.ThrowIf(lesson.GroupId != group.Id, "Lesson does not belong to the group!");

        var updated = new ScheduleLesson(lesson)
        {
            SubjectId = subject.Id,
            DayOfWeek = dayOfWeek,
            StartTime = startTime,
            EndTime = endTime,
            WeekParity = weekParity,
            Room = NormalizeText(room),
            Teacher = NormalizeText(teacher),
        };

        await Validate(group, subject, updated, cancellationToken);

        await storage.ScheduleLessons
            .Update(
                lesson: updated,
                cancellationToken: cancellationToken);

        return updated;
    }

    public async Task Delete(
        ScheduleLesson lesson,
        CancellationToken cancellationToken = default)
    {
        ThonArgumentException.ThrowIfNull(lesson);

        await storage.ScheduleLessons
            .Delete(
                lesson: lesson,
                cancellationToken: cancellationToken);
    }

    private async Task Validate(
        Group group,
        Subject subject,
        ScheduleLesson lesson,
        CancellationToken cancellationToken)
    {
        ThonArgumentException.ThrowIf(!Enum.IsDefined(lesson.DayOfWeek), "Invalid day of week!");
        ThonArgumentException.ThrowIf(!Enum.IsDefined(lesson.WeekParity), "Invalid week parity!");
        ThonArgumentException.ThrowIf(lesson.StartTime >= lesson.EndTime, "Lesson must start before it ends!");

        var groupSubject = await subjectService.GetGroupSubject(group, subject, cancellationToken);
        ThonArgumentException.ThrowIf(groupSubject is null, "Subject is not attached to the group!");

        var lessons = await Get(group, cancellationToken);

        if (lessons.Any(x => x.OverlapsWith(lesson)))
            throw new ThonConflictException("Lesson overlaps with another lesson!");
    }

    private static string? NormalizeText(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }
}
