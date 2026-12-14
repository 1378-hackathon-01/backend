using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thon.App.Services;
using Thon.Core.Models;
using Thon.Web.Authorization;
using Thon.Web.Exceptions;

namespace Thon.Web.Controllers.Institution;

[ApiController]
[Authorize(Policy = AuthPolicies.Institution)]
[Route("faculties")]
public class InstitutionAssignmentsController(
    UserInstitutionService userInstitutionService,
    UserInstitutionAuthService userInstitutionAuthService,
    InstitutionService institutionService,
    SubjectService subjectService,
    BotNotificationService notifications,
    Thon.Storage.StorageService storage)
    : BaseInstitutionController(
        userInstitutionService,
        userInstitutionAuthService,
        institutionService)
{
    public record AssignmentPost(Guid SubjectId, string Description, DateTimeOffset Deadline, string[] Attachments);

    [HttpPost("{facultyId}/groups/{groupId}/assignments")]
    public async Task<IActionResult> Create(Guid facultyId, Guid groupId, AssignmentPost request)
    {
        var group = await GetHeadmanGroup();
        if (group is null || group.Id != groupId || group.FacultyId != facultyId)
            throw new ThonApiForbiddenException("Публикация доступна только старосте своей группы.");
        var subject = await subjectService.Get(request.SubjectId);
        var link = subject is null ? null : await subjectService.GetGroupSubject(group, subject);
        ThonApiNotFoundException.ThrowIfNull(link, "Дисциплина не привязана к группе.");
        if (string.IsNullOrWhiteSpace(request.Description) || request.Description.Length > 2000)
            throw new ThonApiBadRequestException("Укажите описание длиной до 2000 символов.");
        if (request.Attachments.Length > 5 || request.Attachments.Any(x =>
            !Uri.TryCreate(x, UriKind.Absolute, out var url) || url.Scheme != Uri.UriSchemeHttps || x.Length > 1000))
            throw new ThonApiBadRequestException("Допустимо до пяти HTTPS-ссылок длиной до 1000 символов.");
        if (request.Deadline <= DateTimeOffset.UtcNow)
            throw new ThonApiBadRequestException("Дедлайн должен быть в будущем.");

        await storage.Assignments.Insert(link.Id, request.Description.Trim(), request.Deadline.UtcDateTime, request.Attachments);
        await notifications.NotifyGroup(group, StudentRequestEvent.AssignmentPublished,
            $"Новое задание по дисциплине «{subject!.Title}». Дедлайн {request.Deadline.UtcDateTime:dd.MM.yyyy HH:mm} UTC.\n{request.Description.Trim()}");
        return NoContent();
    }
}
