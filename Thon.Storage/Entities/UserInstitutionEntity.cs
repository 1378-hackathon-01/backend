using Thon.Core.Models;

namespace Thon.Storage.Entities;

internal class UserInstitutionEntity : BaseInstitutionModelEntity, IEntity<UserInstitution>
{
    public string Login { get; set; }

    public string FullName { get; set; }

    public string PasswordHash { get; set; }

    public Guid? GroupId { get; set; }

    public Guid? StudentId { get; set; }

    public UserInstitutionEntity(UserInstitution model) : base(model)
    {
        Login = model.Login;
        FullName = model.FullName;
        PasswordHash = model.PasswordHash;
        GroupId = model.GroupId;
        StudentId = model.StudentId;
    }

    public UserInstitutionEntity(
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
            updatedAtUtc:updatedAtUtc)
    {
        Login = login;
        FullName = fullName;
        PasswordHash = passwordHash;
        GroupId = groupId;
        StudentId = studentId;
    }

    public new UserInstitution GetModel()
    {
        return new UserInstitution(
            id: Id,
            institutionId: InstitutionId,
            login: Login,
            fullName: FullName,
            passwordHash: PasswordHash,
            groupId: GroupId,
            studentId: StudentId,
            createdAtUtc: CreatedAtUtc,
            updatedAtUtc: UpdatedAtUtc);
    }
}
