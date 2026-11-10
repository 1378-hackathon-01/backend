using System.Text.Json.Serialization;
using Thon.Core.Models;
using Thon.Web.Helpers;

namespace Thon.Web.Entities.Institution;

public class InstitutionScheduleLessonBrief(ScheduleLesson lesson, Subject subject)
{
    public Guid Id { get; } = lesson.Id;

    public Guid SubjectId { get; } = subject.Id;

    public string SubjectTitle { get; } = subject.Title;

    public string SubjectAbbreviation { get; } = subject.Abbreviation;

    public int DayOfWeek { get; } = IsoDayOfWeek.From(lesson.DayOfWeek);

    public TimeOnly StartTime { get; } = lesson.StartTime;

    public TimeOnly EndTime { get; } = lesson.EndTime;

    [JsonConverter(typeof(JsonStringEnumConverter<WeekParity>))]
    public WeekParity WeekParity { get; } = lesson.WeekParity;

    public string? Room { get; } = lesson.Room;

    public string? Teacher { get; } = lesson.Teacher;
}
