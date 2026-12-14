namespace Thon.Storage.Entities;

internal class AssignmentEntity
{
    public Guid Id { get; set; }
    public Guid GroupSubjectId { get; set; }
    public string Description { get; set; } = "";
    public DateTime Deadline { get; set; }
    public string[] Attachments { get; set; } = [];
}
