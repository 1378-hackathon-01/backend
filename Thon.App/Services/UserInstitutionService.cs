using System.Threading.Tasks;
using Thon.App.Exceptions;
using Thon.App.Helpers;
using Thon.Core.Models;
using Thon.Storage;

namespace Thon.App.Services;

public class UserInstitutionService(
    StorageService storage,
    Hasher hasher)
{
    public async Task<UserInstitution?> Get(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var user = await storage.UserInstitutions.Get(
            id: id, 
            cancellationToken: cancellationToken);

        return user;
    }

    public async Task<UserInstitution?> Get(
        string login,
        string password,
        CancellationToken cancellationToken = default)
    {
        ThonArgumentException.ThrowIfNullOrWhiteSpace(login);
        ThonArgumentException.ThrowIfNullOrWhiteSpace(password);

        login = login.Trim().ToLower();
        password = password.Trim();

        var user = await storage
            .UserInstitutions
            .Get(
                login: login,
                cancellationToken: cancellationToken);

        if (user is null)
            return null;

        if (!hasher.VerifySha256Salted(password, user.PasswordHash))
            return null;

        return user;
    }

    /// <summary>
    /// Старосты группы.
    /// </summary>
    public async Task<IReadOnlyList<UserInstitution>> GetHeadmen(
        Group group,
        CancellationToken cancellationToken = default)
    {
        ThonArgumentException.ThrowIfNull(group);

        return await storage.UserInstitutions.Get(
            group: group,
            cancellationToken: cancellationToken);
    }

    public async Task<UserInstitution> Create(
        Institution institution,
        string login,
        string password,
        string fullName,
        Group? group = null,
        Guid? studentId = null,
        CancellationToken cancellationToken = default)
    {
        ThonArgumentException.ThrowIfNull(institution);
        ThonArgumentException.ThrowIfNullOrWhiteSpace(login);
        ThonArgumentException.ThrowIfNullOrWhiteSpace(password);
        ThonArgumentException.ThrowIfNullOrWhiteSpace(fullName);

        login = login.Trim().ToLower();
        password = password.Trim();
        fullName = fullName.Trim();

        var user = new UserInstitution(
            institution: institution,
            login: login,
            fullName: fullName,
            passwordHash: hasher.Sha256Salted(password))
        {
            GroupId = group?.Id,
            StudentId = studentId,
        };

        try
        {
            await storage.UserInstitutions.Insert(user, cancellationToken);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException e)
            when (e.InnerException is Npgsql.PostgresException { ConstraintName: "ux_headman_student" })
        {
            throw new ThonConflictException("Студент уже назначен старостой.");
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException e)
            when (e.InnerException is Npgsql.PostgresException { ConstraintName: "fk_headman_approval" })
        {
            throw new ThonConflictException("Студент больше не состоит в группе.");
        }

        return user;
    }

    public async Task Delete(
        UserInstitution user,
        CancellationToken cancellationToken = default)
    {
        ThonArgumentException.ThrowIfNull(user);

        await storage.UserInstitutions.Delete(
            user: user,
            cancellationToken: cancellationToken);
    }
}
