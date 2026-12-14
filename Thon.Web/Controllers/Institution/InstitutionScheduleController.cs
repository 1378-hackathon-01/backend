using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thon.App.Services;
using Thon.Core.Models;
using Thon.Web.Authorization;
using Thon.Web.Entities.Institution;
using Thon.Web.Exceptions;
using Thon.Web.Helpers;

namespace Thon.Web.Controllers.Institution;

[ApiController]
[Authorize(Policy = AuthPolicies.Institution)]
[Route("faculties")]
public class InstitutionScheduleController(
    UserInstitutionService userInstitutionService,
    UserInstitutionAuthService userInstitutionAuthService,
    InstitutionService institutionService,
    FacultyService facultyService,
    GroupService groupService,
    SubjectService subjectService,
    BotNotificationService notifications,
    ScheduleService scheduleService)
    : BaseInstitutionController(
        userInstitutionService,
        userInstitutionAuthService,
        institutionService)
{
    [HttpGet("{facultyId}/groups/{groupId}/schedule")]
    public async Task<IReadOnlyList<InstitutionScheduleLessonBrief>> Get(Guid facultyId, Guid groupId)
    {
        var group = await GetGroup(facultyId, groupId);
        var lessons = await scheduleService.Get(group);
        var responses = new List<InstitutionScheduleLessonBrief>();

        foreach (var lesson in lessons)
        {
            var subject = await subjectService.Get(lesson.SubjectId);
            ThonApiNotFoundException.ThrowIfNull(subject, "Subject not found!");

            responses.Add(new InstitutionScheduleLessonBrief(lesson, subject));
        }

        return responses;
    }

    [HttpPost("{facultyId}/groups/{groupId}/schedule")]
    public async Task<InstitutionScheduleLessonBrief> Create(
        Guid facultyId,
        Guid groupId,
        [FromBody] InstitutionScheduleLessonPost request)
    {
        ThonApiBadRequestException.ThrowIfNull(request);

        var institution = await GetInstitution();
        var group = await GetGroup(facultyId, groupId);
        var subject = await subjectService.Get(request.SubjectId);

        if (subject is null || subject.InstitutionId != institution.Id)
            throw new ThonApiNotFoundException("Subject not found!");

        var lesson = await scheduleService.Create(
            group: group,
            subject: subject,
            dayOfWeek: IsoDayOfWeek.To(request.DayOfWeek),
            startTime: request.StartTime,
            endTime: request.EndTime,
            weekParity: request.WeekParity,
            room: request.Room,
            teacher: request.Teacher);

        await NotifyChange(group, lesson, subject.Title, "Добавлено");
        return new InstitutionScheduleLessonBrief(lesson, subject);
    }

    [HttpPut("{facultyId}/groups/{groupId}/schedule/{lessonId}")]
    public async Task<InstitutionScheduleLessonBrief> Update(
        Guid facultyId,
        Guid groupId,
        Guid lessonId,
        [FromBody] InstitutionScheduleLessonPost request)
    {
        ThonApiBadRequestException.ThrowIfNull(request);

        var institution = await GetInstitution();
        var group = await GetGroup(facultyId, groupId);
        var lesson = await scheduleService.Get(lessonId);

        if (lesson is null || lesson.GroupId != group.Id)
            throw new ThonApiNotFoundException("Lesson not found!");

        var subject = await subjectService.Get(request.SubjectId);

        if (subject is null || subject.InstitutionId != institution.Id)
            throw new ThonApiNotFoundException("Subject not found!");

        var updated = await scheduleService.Update(
            lesson: lesson,
            group: group,
            subject: subject,
            dayOfWeek: IsoDayOfWeek.To(request.DayOfWeek),
            startTime: request.StartTime,
            endTime: request.EndTime,
            weekParity: request.WeekParity,
            room: request.Room,
            teacher: request.Teacher);

        await NotifyChange(group, updated, subject.Title, "Изменено");
        return new InstitutionScheduleLessonBrief(updated, subject);
    }

    [HttpDelete("{facultyId}/groups/{groupId}/schedule/{lessonId}")]
    public async Task Delete(Guid facultyId, Guid groupId, Guid lessonId)
    {
        var group = await GetGroup(facultyId, groupId);
        var lesson = await scheduleService.Get(lessonId);

        if (lesson is null || lesson.GroupId != group.Id)
            throw new ThonApiNotFoundException("Lesson not found!");

        var subject = await subjectService.Get(lesson.SubjectId);
        await scheduleService.Delete(lesson);
        await NotifyChange(group, lesson, subject?.Title ?? "Занятие", "Отменено");
    }

    private Task NotifyChange(Group group, ScheduleLesson lesson, string subject, string action)
    {
        var day = System.Globalization.CultureInfo.GetCultureInfo("ru-RU").DateTimeFormat.GetDayName(lesson.DayOfWeek);
        var parity = lesson.WeekParity switch
        {
            WeekParity.Odd => ", нечётные недели",
            WeekParity.Even => ", чётные недели",
            _ => ", каждую неделю"
        };
        var teacher = string.IsNullOrEmpty(lesson.Teacher) ? "" : $", {lesson.Teacher}";
        var room = string.IsNullOrEmpty(lesson.Room) ? "" : $", ауд. {lesson.Room}";
        return notifications.NotifyGroup(group, StudentRequestEvent.ScheduleChanged,
            $"{action} занятие «{subject}» — {day}, {lesson.StartTime:HH:mm}–{lesson.EndTime:HH:mm}{parity}{room}{teacher}.");
    }

    private async Task<Group> GetGroup(Guid facultyId, Guid groupId)
    {
        var institution = await GetInstitution();
        var faculty = await facultyService.Get(facultyId);
        var group = await groupService.Get(groupId);

        if (faculty is null || faculty.InstitutionId != institution.Id)
            throw new ThonApiNotFoundException("Faculty not found!");

        if (group is null || group.FacultyId != faculty.Id)
            throw new ThonApiNotFoundException("Group not found!");

        await EnsureGroupAccess(group);

        return group;
    }
}
