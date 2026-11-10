using Thon.App;
using Thon.App.Helpers;

namespace Thon.Tests;

public class HasherTests
{
    private readonly Hasher _hasher = new(new ThonConfigurationHasher("salt-1", "salt-2"));

    [Fact]
    public void Sha256_ReturnsKnownLowercaseHex()
    {
        Assert.Equal(
            "2cf24dba5fb0a30e26e83b2ac5b9e29e1b161e5c1fa7425e73043362938b9824",
            _hasher.Sha256("hello"));
    }

    [Fact]
    public void Sha256Salted_DiffersFromPlainHash_AndVerifies()
    {
        var salted = _hasher.Sha256Salted("password");

        Assert.NotEqual(_hasher.Sha256("password"), salted);
        Assert.True(_hasher.VerifySha256Salted("password", salted));
        Assert.False(_hasher.VerifySha256Salted("Password", salted));
    }

    [Fact]
    public void Sha256Salted_DependsOnSalts()
    {
        var other = new Hasher(new ThonConfigurationHasher("another", "salt-2"));

        Assert.NotEqual(_hasher.Sha256Salted("password"), other.Sha256Salted("password"));
    }
}
