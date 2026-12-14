using Microsoft.EntityFrameworkCore;
using Thon.Core.Models;
using Thon.Storage.Entities;

namespace Thon.Storage.Storages;

public class AssignmentStorage
{
    private readonly DatabaseContextFactory _factory;
    internal AssignmentStorage(DatabaseContextFactory factory) => _factory = factory;

    public async Task Insert(Guid groupSubjectId, string description, DateTime deadline, string[] attachments)
    {
        using var context = _factory.CreateDbContext();
        context.Assignments.Add(new AssignmentEntity
        {
            GroupSubjectId = groupSubjectId,
            Description = description,
            Deadline = deadline,
            Attachments = attachments
        });
        await context.SaveChangesAsync();
    }

    public async Task<List<Assignment>> GetActive(Guid groupId)
    {
        using var context = _factory.CreateDbContext();
        return await (from task in context.Assignments
                      join link in context.GroupSubjects on task.GroupSubjectId equals link.Id
                      join subject in context.Subjects on link.SubjectId equals subject.Id
                      where link.GroupId == groupId && task.Deadline > DateTime.UtcNow
                      orderby task.Deadline, task.Id
                      select new Assignment(task.Id, subject.Title, task.Description, task.Deadline, task.Attachments))
                     .ToListAsync();
    }
}
