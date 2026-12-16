namespace Thon.Storage.Entities;

internal class AssignmentReminderEntity
{
    public Guid AssignmentId { get; set; }
    public Guid StudentId { get; set; }
    public required string Webhook { get; set; }
    public DateTime RetryAfter { get; set; }
    public bool Delivered { get; set; }
}
