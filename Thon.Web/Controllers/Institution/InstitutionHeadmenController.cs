using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thon.App.Helpers;
using Thon.App.Services;
using Thon.Core.Models;
using Thon.Web.Authorization;
using Thon.Web.Entities.Institution;
using Thon.Web.Exceptions;

namespace Thon.Web.Controllers.Institution;

/// <summary>
/// Управление старостами группы — только для сотрудников вуза.
/// </summary>
[ApiController]
[Authorize(Policy = AuthPolicies.Institution)]
[Route("faculties")]
public class InstitutionHeadmenController(
    UserInstitutionService userInstitutionService,
    UserInstitutionAuthService userInstitutionAuthService,
    InstitutionService institutionService,
    FacultyService facultyService,
    GroupService groupService,
    StudentService studentService)
    : BaseInstitutionController(
        userInstitutionService,
        userInstitutionAuthService,
        institutionService)
{
    [HttpGet("{facultyId}/groups/{groupId}/headmen")]
    public async Task<IReadOnlyList<InstitutionHeadmanBrief>> Get(Guid facultyId, Guid groupId)
    {
        var group = await GetGroup(facultyId, groupId);
        var headmen = await UserInstitutionService.GetHeadmen(group);

        return headmen
            .Select(x => new InstitutionHeadmanBrief(x))
            .ToList();
    }

    [HttpPost("{facultyId}/groups/{groupId}/headmen")]
    public async Task<InstitutionHeadmanPostFull> Create(
        Guid facultyId,
        Guid groupId,
        [FromBody] InstitutionHeadmanPost request)
    {
        ThonApiBadRequestException.ThrowIfNull(request);
        ThonApiBadRequestException.ThrowIf(request.StudentId == Guid.Empty, "Выберите студента.");

        var group = await GetGroup(facultyId, groupId);
        var institution = await GetInstitution();
        var student = await studentService.Get(request.StudentId);
        ThonApiNotFoundException.ThrowIfNull(student, "Студент не найден.");
        var approval = await studentService.ApproveGet(student);
        if (approval?.GroupId != group.Id)
            throw new ThonApiNotFoundException("Студент не состоит в этой группе.");
        var password = CredentialsGenerator.Password();

        var headman = await UserInstitutionService.Create(
            institution: institution,
            login: CredentialsGenerator.Login("headman"),
            password: password,
            fullName: string.IsNullOrWhiteSpace(student.FullName) ? student.Id.ToString() : student.FullName,
            studentId: student.Id,
            group: group);

        return new InstitutionHeadmanPostFull(headman, password);
    }

    [HttpDelete("{facultyId}/groups/{groupId}/headmen/{userId}")]
    public async Task Delete(Guid facultyId, Guid groupId, Guid userId)
    {
        var group = await GetGroup(facultyId, groupId);
        var headman = await UserInstitutionService.Get(userId);

        if (headman is null || headman.GroupId != group.Id)
            throw new ThonApiNotFoundException("Headman not found!");

        await UserInstitutionService.Delete(headman);
    }

    private async Task<Group> GetGroup(Guid facultyId, Guid groupId)
    {
        await EnsureStaff();

        var institution = await GetInstitution();
        var faculty = await facultyService.Get(facultyId);
        var group = await groupService.Get(groupId);

        if (faculty is null || faculty.InstitutionId != institution.Id)
            throw new ThonApiNotFoundException("Faculty not found!");

        if (group is null || group.FacultyId != faculty.Id)
            throw new ThonApiNotFoundException("Group not found!");

        return group;
    }
}
