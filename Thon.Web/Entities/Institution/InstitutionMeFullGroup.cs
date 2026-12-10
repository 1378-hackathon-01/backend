using Thon.Core.Models;

namespace Thon.Web.Entities.Institution;

/// <summary>
/// Группа старосты.
/// </summary>
public class InstitutionMeFullGroup(Group group)
{
    public Guid Id { get; } = group.Id;

    public Guid FacultyId { get; } = group.FacultyId;

    public string Title { get; } = group.Title;

    public string Abbreviation { get; } = group.Abbreviation;
}
