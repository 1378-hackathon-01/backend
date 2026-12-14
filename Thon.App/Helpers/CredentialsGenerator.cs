using System.Security.Cryptography;

namespace Thon.App.Helpers;

/// <summary>
/// Генерация логинов и паролей для выдаваемых учётных записей.
/// </summary>
public static class CredentialsGenerator
{
    private const string PasswordChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_!?()*";

    public static string Login(string prefix)
    {
        var part2 = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var part3 = Guid.NewGuid().ToString().ToLower().Replace("-", "");
        return string.Join("_", prefix, part2, part3);
    }

    public static string Password()
    {
        // Криптостойкий генератор: Random предсказуем и для паролей не годится
        return RandomNumberGenerator.GetString(PasswordChars, 16);
    }
}
