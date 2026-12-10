using Microsoft.EntityFrameworkCore;
using Thon.Core.Models;
using Thon.Storage.Entities;

namespace Thon.Storage.Storages;

public class ScheduleLessonStorage
{
    private readonly DatabaseContextFactory _dbContextFactory;

    internal ScheduleLessonStorage(DatabaseContextFactory dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<IReadOnlyList<ScheduleLesson>> Get(
        Group group,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(group);

        using var context = _dbContextFactory.CreateDbContext();

        var entities = await context
            .ScheduleLessons
            .AsNoTracking()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        return entities
            .Select(x => x.GetModel())
            .ToList();
    }

    public async Task<ScheduleLesson?> Get(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var context = _dbContextFactory.CreateDbContext();

        var entity = await context
            .ScheduleLessons
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity?.GetModel();
    }

    public async Task Insert(
        ScheduleLesson lesson,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lesson);

        using var context = _dbContextFactory.CreateDbContext();

        var entity = new ScheduleLessonEntity(lesson);
        context.ScheduleLessons.Add(entity);

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task Update(
        ScheduleLesson lesson,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lesson);

        using var context = _dbContextFactory.CreateDbContext();

        var entity = new ScheduleLessonEntity(lesson);
        context.ScheduleLessons.Attach(entity);
        context.ScheduleLessons.Update(entity);

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task Delete(
        ScheduleLesson lesson,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lesson);

        using var context = _dbContextFactory.CreateDbContext();

        var entity = new ScheduleLessonEntity(lesson);
        context.ScheduleLessons.Attach(entity);
        context.ScheduleLessons.Remove(entity);

        await context.SaveChangesAsync(cancellationToken);
    }
}
