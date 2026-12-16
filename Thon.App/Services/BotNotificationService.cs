using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Thon.Core.Models;

namespace Thon.App.Services;

public enum StudentRequestEvent
{
    Approved,
    Declined,
    AssignmentPublished,
    ScheduleChanged,
    AssignmentReminder
}

/// <summary>
/// Тело запроса к вебхуку бота. Содержит ID студента во всех мессенджерах —
/// каждый бот берёт свой и пишет студенту напрямую, даже если ничего о нём не помнит.
/// </summary>
public record BotNotification(
    [property: JsonConverter(typeof(JsonStringEnumConverter<StudentRequestEvent>))] StudentRequestEvent Event,
    Guid StudentId,
    string? FullName,
    long? MaxId,
    long? TelegramId,
    long? VkId,
    string Institution,
    string Faculty,
    string Group,
    string? Message = null)
{
    public static BotNotification Create(
        StudentRequestEvent @event, Student student, Institution institution, Faculty faculty, Group group) =>
        new(@event, student.Id, student.FullName, student.MaxId, student.TelegramId, student.VkId,
            institution.Title, faculty.Title, group.Title);
}

/// <summary>
/// Отправляет ботам события о заявках студентов. Отправка идёт в фоне:
/// недоступный бот не должен ломать одобрение заявки в панели вуза.
/// </summary>
public class BotNotificationService(
    ThonConfigurationNotifications configuration,
    Thon.Storage.StorageService storage,
    ILogger<BotNotificationService> logger)
{
    public const string SecretHeader = "X-StudGram-Secret";

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(1) };

    public void StudentRequestApproved(Student student, Institution institution, Faculty faculty, Group group) =>
        Send(BotNotification.Create(StudentRequestEvent.Approved, student, institution, faculty, group));

    public void StudentRequestDeclined(Student student, Institution institution, Faculty faculty, Group group) =>
        Send(BotNotification.Create(StudentRequestEvent.Declined, student, institution, faculty, group));

    public async Task NotifyGroup(Group group, StudentRequestEvent kind, string message)
    {
        if (configuration.BotWebhookUrls.Count == 0) return;
        try
        {
            foreach (var student in await storage.Students.GetApprovedGroupMembers(group.Id))
                Send(new BotNotification(kind, student.Id, student.FullName, student.MaxId, student.TelegramId,
                    student.VkId, "", "", group.Title, message));
        }
        catch (Exception e)
        {
            logger.LogError(e, "Could not load notification recipients for group {GroupId}", group.Id);
        }
    }

    private void Send(BotNotification notification)
    {
        foreach (var url in configuration.BotWebhookUrls)
            _ = Task.Run(() => Post(url, notification));
    }

    internal async Task<bool> Post(string url, BotNotification notification, CancellationToken token = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(notification, options: JsonOptions)
            };
            if (!string.IsNullOrEmpty(configuration.BotWebhookSecret))
                request.Headers.Add(SecretHeader, configuration.BotWebhookSecret);

            using var response = await Http.SendAsync(request, token);
            if (!response.IsSuccessStatusCode)
                logger.LogWarning("Bot webhook {Url} returned {Status} for {Event} of student {StudentId}",
                    url, (int)response.StatusCode, notification.Event, notification.StudentId);
            return response.IsSuccessStatusCode;
        }
        catch (Exception e) when (!token.IsCancellationRequested)
        {
            logger.LogWarning(e, "Bot webhook {Url} failed for {Event} of student {StudentId}",
                url, notification.Event, notification.StudentId);
            return false;
        }
    }
}
