using Thon.Core.Models;

namespace Thon.Web.Entities.Institution;

/// <summary>
/// Учётные данные нового старосты: пароль показывается только один раз.
/// </summary>
public class InstitutionHeadmanPostFull(UserInstitution user, string password)
{
    public InstitutionHeadmanBrief Headman { get; } = new InstitutionHeadmanBrief(user);

    public string Login { get; } = user.Login;

    public string Password { get; } = password;
}
