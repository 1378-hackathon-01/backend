using System.Text.Json;
using Thon.App;
using Thon.App.Services;
using Thon.Core.Models;

namespace Thon.Tests;

public class BotNotificationTests
{
    [Theory]
    [InlineData(null, new string[0])]
    [InlineData("  ", new string[0])]
    [InlineData("http://a:8081/notify", new[] { "http://a:8081/notify" })]
    [InlineData("http://a/notify, http://b/notify;http://c/notify", new[] { "http://a/notify", "http://b/notify", "http://c/notify" })]
    public void ParseUrls_SplitsAndTrims(string? value, string[] expected)
    {
        Assert.Equal(expected, ThonConfigurationNotifications.ParseUrls(value));
    }

    [Fact]
    public void Notification_SerializesEventAsStringAndSkipsMissingMessengerIds()
    {
        var student = new Student { FullName = "Иванов Иван", TelegramId = 42 };
        var notification = new BotNotification(
            StudentRequestEvent.Declined, student.Id, student.FullName, student.MaxId, student.TelegramId, student.VkId,
            "ЛЭТИ", "ФКТИ", "1378");

        var json = JsonSerializer.Serialize(notification, BotNotificationService.JsonOptions);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.Equal("Declined", root.GetProperty("event").GetString());
        Assert.Equal(42, root.GetProperty("telegramId").GetInt64());
        Assert.Equal("1378", root.GetProperty("group").GetString());
        Assert.False(root.TryGetProperty("maxId", out _));
    }
}
