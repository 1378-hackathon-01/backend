namespace Thon.Core.Models;

public record Assignment(Guid Id, string Subject, string Description, DateTime Deadline, string[] Attachments);
