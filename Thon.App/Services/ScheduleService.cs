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
        ThonArgumentException.ThrowIf(!Enum.IsDefined(dayOfWeek), "Invalid day of week!");
        ThonArgumentException.ThrowIf(!Enum.IsDefined(weekParity), "Invalid week parity!");
        ThonArgumentException.ThrowIf(startTime >= endTime, "Lesson must start before it ends!");

        var groupSubject = await subjectService.GetGroupSubject(group, subject, cancellationToken);
        ThonArgumentException.ThrowIf(groupSubject is null, "Subject is not attached to the group!");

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

        var lessons = await Get(group, cancellationToken);

        if (lessons.Any(x => x.OverlapsWith(lesson)))
            throw new ThonConflictException("Lesson overlaps with another lesson!");

        await storage.ScheduleLessons
            .Insert(
                lesson: lesson,
                cancellationToken: cancellationToken);

        return lesson;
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

    private static string? NormalizeText(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }
}
