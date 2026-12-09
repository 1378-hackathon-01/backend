namespace Thon.App;

/// <summary>
/// Вебхуки ботов, которые получают события о заявках студентов (одобрение/отклонение).
/// Пустой список — уведомления выключены.
/// </summary>
public class ThonConfigurationNotifications
{
    public IReadOnlyList<string> BotWebhookUrls { get; }

    public string? BotWebhookSecret { get; }

    public ThonConfigurationNotifications(IReadOnlyList<string> botWebhookUrls, string? botWebhookSecret)
    {
        BotWebhookUrls = botWebhookUrls ?? [];
        BotWebhookSecret = botWebhookSecret;
    }

    /// <summary>
    /// Разбирает список адресов из строки: разделители — запятая, точка с запятой или пробел.
    /// </summary>
    public static IReadOnlyList<string> ParseUrls(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? []
            : value.Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
