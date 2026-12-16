using Microsoft.EntityFrameworkCore;

namespace Thon.Storage.Storages;

public record DueReminder(Guid AssignmentId, Guid StudentId, long? MaxId, long? TelegramId,
    string Subject, string Description, DateTime Deadline);

public class AssignmentReminderStorage
{
    private readonly DatabaseContextFactory _factory;
    internal AssignmentReminderStorage(DatabaseContextFactory factory) => _factory = factory;

    // Reserve one delivery atomically. A crashed worker releases its reservation after five minutes.
    public async Task<DueReminder?> Claim(string webhook, CancellationToken token)
    {
        using var db = _factory.CreateDbContext();
        var rows = await db.Database.SqlQuery<DueReminder>($"""
            WITH due AS (
                SELECT a."Id" AS "AssignmentId", s."Id" AS "StudentId", s."MaxId", s."TelegramId",
                       subject."Title" AS "Subject", a."Description", a."Deadline"
                FROM "Assignments" a
                JOIN "GroupSubjects" gs ON gs."Id" = a."GroupSubjectId"
                JOIN "Subjects" subject ON subject."Id" = gs."SubjectId"
                JOIN "StudentsApproved" approved ON approved."GroupId" = gs."GroupId"
                JOIN "Students" s ON s."Id" = approved."StudentId"
                WHERE a."Deadline" > now() AND a."Deadline" <= now() + interval '24 hours'
                  AND (s."MaxId" IS NOT NULL OR s."TelegramId" IS NOT NULL)
                  AND NOT EXISTS (SELECT FROM "AssignmentCompletions" c
                      WHERE c."StudentId" = s."Id" AND c."AssignmentId" = a."Id")
                  AND NOT EXISTS (SELECT FROM "AssignmentReminders" r
                      WHERE r."StudentId" = s."Id" AND r."AssignmentId" = a."Id"
                        AND r."Webhook" = {webhook} AND (r."Delivered" OR r."RetryAfter" > now()))
                ORDER BY a."Deadline", a."Id", s."Id"
                LIMIT 1
            ), claimed AS (
                INSERT INTO "AssignmentReminders" ("AssignmentId", "StudentId", "Webhook", "RetryAfter", "Delivered")
                SELECT "AssignmentId", "StudentId", {webhook}, now() + interval '5 minutes', false FROM due
                ON CONFLICT ("AssignmentId", "StudentId", "Webhook") DO UPDATE SET "RetryAfter" = EXCLUDED."RetryAfter"
                WHERE NOT "AssignmentReminders"."Delivered" AND "AssignmentReminders"."RetryAfter" <= now()
                RETURNING "AssignmentId", "StudentId"
            )
            SELECT due.* FROM due JOIN claimed USING ("AssignmentId", "StudentId")
            """).ToListAsync(token);
        return rows.SingleOrDefault();
    }

    public async Task MarkDelivered(DueReminder reminder, string webhook, CancellationToken token)
    {
        using var db = _factory.CreateDbContext();
        await db.AssignmentReminders.Where(x => x.AssignmentId == reminder.AssignmentId
            && x.StudentId == reminder.StudentId && x.Webhook == webhook)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.Delivered, true), token);
    }
}
