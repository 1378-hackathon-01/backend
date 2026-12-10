using Thon.Core.Models;

using InstitutionModel = Thon.Core.Models.Institution;

namespace Thon.Web.Entities.Institution;

public class InstitutionMeFull(UserInstitution user, InstitutionModel institution, Group? group)
{
    public InstitutionMeFullUser User { get; } = new InstitutionMeFullUser(user);

    public InstitutionMeFullInstitution Institution { get; } = new InstitutionMeFullInstitution(institution);

    /// <summary>
    /// Группа старосты; у сотрудника вуза не задана.
    /// </summary>
    public InstitutionMeFullGroup? Group { get; } = group is null ? null : new InstitutionMeFullGroup(group);
}
