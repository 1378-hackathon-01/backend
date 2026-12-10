using Thon.Core.Models;

namespace Thon.Tests;

public class UserInstitutionTests
{
    private static UserInstitution User(Guid? groupId) => new(
        id: Guid.NewGuid(),
        institutionId: Guid.NewGuid(),
        login: "login",
        fullName: "Иванов Иван",
        passwordHash: "hash",
        groupId: groupId,
        createdAtUtc: DateTime.UtcNow,
        updatedAtUtc: DateTime.UtcNow);

    [Fact]
    public void IsHeadman_DependsOnGroup()
    {
        Assert.False(User(null).IsHeadman);
        Assert.True(User(Guid.NewGuid()).IsHeadman);
    }

    [Fact]
    public void CopyConstructor_KeepsGroup()
    {
        var headman = User(Guid.NewGuid());
        var copy = new UserInstitution(headman) { FullName = "Петров Пётр" };

        Assert.Equal(headman.GroupId, copy.GroupId);
        Assert.True(copy.IsHeadman);
    }
}
