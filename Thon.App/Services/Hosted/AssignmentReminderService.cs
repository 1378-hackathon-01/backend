using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Thon.Storage;

namespace Thon.App.Services.Hosted;

public class AssignmentReminderService(StorageService storage, ThonConfigurationNotifications configuration,
    BotNotificationService notifications, ILogger<AssignmentReminderService> logger) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Task.WhenAll(configuration.BotWebhookUrls.Distinct().Select(url => Run(url, stoppingToken)));

    private async Task Run(string webhook, CancellationToken token)
    {
        // Yield before opening a database connection so startup tasks can finish.
        await Task.Yield();
        while (!token.IsCancellationRequested)
        {
            try
            {
                var reminder = await storage.AssignmentReminders.Claim(webhook, token);
                if (reminder is not null)
                {
                    var message = $"Напоминание по дисциплине «{reminder.Subject}». " +
                        $"Сдать до {reminder.Deadline:dd.MM.yyyy HH:mm} UTC.\n{reminder.Description}";
                    var notification = new BotNotification(StudentRequestEvent.AssignmentReminder, reminder.StudentId,
                        null, reminder.MaxId, reminder.TelegramId, null, "", "", "", message);
                    if (await notifications.Post(webhook, notification, token))
                        await storage.AssignmentReminders.MarkDelivered(reminder, webhook, token);
                    continue;
                }
            }
            catch (Exception e) when (!token.IsCancellationRequested)
            {
                logger.LogError(e, "Error processing assignment reminders");
            }
            await Task.Delay(TimeSpan.FromMinutes(1), token);
        }
    }
}
