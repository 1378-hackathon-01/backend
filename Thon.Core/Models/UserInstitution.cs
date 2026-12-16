namespace Thon.Core.Models;

/// <summary>
/// Пользователь учебного заведения.
/// </summary>
public class UserInstitution : BaseInstitutionModel
{
    /// <summary>
    /// Логин пользователя.
    /// </summary>
    public string Login { get; }

    /// <summary>
    /// Полное имя пользователя.
    /// </summary>
    public string FullName { get; init; }

    /// <summary>
    /// Хеш пароля пользователя.
    /// </summary>
    public string PasswordHash { get; init; }

    /// <summary>
    /// Группа старосты; null — сотрудник вуза с доступом ко всему вузу.
    /// </summary>
    public Guid? GroupId { get; init; }

    public Guid? StudentId { get; init; }

    /// <summary>
    /// Староста: доступ только к своей группе, без управления структурой вуза.
    /// </summary>
    public bool IsHeadman => GroupId is not null;

    /// <summary>
    /// Создание нового пользователя учебного заведения.
    /// </summary>
    /// <param name="institution">Учебное заведение.</param>
    /// <param name="login">Логин.</param>
    /// <param name="fullName">Полное имя.</param>
    /// <param name="passwordHash">Хеш пароля.</param>
    public UserInstitution(
        Institution institution,
        string login,
        string fullName,
        string passwordHash) 
        : base(institution)
    {
        Login = login;
        FullName = fullName;
        PasswordHash = passwordHash;
    }

    /// <summary>
    /// Копирование пользователя учебного заведения.
    /// </summary>
    public UserInstitution(UserInstitution model) : base(model)
    {
        Login = model.Login;
        FullName = model.FullName;
        PasswordHash = model.PasswordHash;
        GroupId = model.GroupId;
        StudentId = model.StudentId;
    }

    /// <summary>
    /// Восстановление пользователя учебного заведения.
    /// </summary>
    public UserInstitution(
        Guid id,
        Guid institutionId,
        string login,
        string fullName,
        string passwordHash,
        Guid? groupId,
        DateTime createdAtUtc,
        DateTime updatedAtUtc,
        Guid? studentId = null) 
        : base(
            id: id,
            institutionId: institutionId,
            createdAtUtc: createdAtUtc,
            updatedAtUtc: updatedAtUtc)
    {
        Login = login;
        FullName = fullName;
        PasswordHash = passwordHash;
        GroupId = groupId;
        StudentId = studentId;
    }
}
