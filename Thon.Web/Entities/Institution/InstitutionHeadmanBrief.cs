using Thon.Core.Models;

namespace Thon.Web.Entities.Institution;

public class InstitutionHeadmanBrief(UserInstitution user)
{
    public Guid Id { get; } = user.Id;

    public Guid? StudentId { get; } = user.StudentId;

    public string FullName { get; } = user.FullName;

    public string Login { get; } = user.Login;

    public DateTime CreatedAtUtc { get; } = user.CreatedAtUtc;
}
