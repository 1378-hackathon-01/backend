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

    public async Task<bool> Complete(Guid studentId, Guid assignmentId)
    {
        using var context = _factory.CreateDbContext();
        var count = await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "AssignmentCompletions" ("StudentId", "AssignmentId")
            SELECT DISTINCT approved."StudentId", task."Id"
            FROM "Assignments" task
            JOIN "GroupSubjects" link ON link."Id" = task."GroupSubjectId"
            JOIN "StudentsApproved" approved ON approved."GroupId" = link."GroupId"
            WHERE approved."StudentId" = {studentId} AND task."Id" = {assignmentId}
            ON CONFLICT ("StudentId", "AssignmentId") DO UPDATE SET "AssignmentId" = EXCLUDED."AssignmentId"
            """);
        return count > 0;
    }

    public async Task<List<Assignment>> GetActive(Guid groupId, Guid studentId)
    {
        using var context = _factory.CreateDbContext();
        return await (from task in context.Assignments
                      join link in context.GroupSubjects on task.GroupSubjectId equals link.Id
                      join subject in context.Subjects on link.SubjectId equals subject.Id
                      where link.GroupId == groupId && task.Deadline > DateTime.UtcNow
                         && !context.AssignmentCompletions.Any(x => x.StudentId == studentId && x.AssignmentId == task.Id)
                      orderby task.Deadline, task.Id
                      select new Assignment(task.Id, subject.Title, task.Description, task.Deadline, task.Attachments))
                     .ToListAsync();
    }
}
