using Thon.Core.Models;

namespace Thon.Storage.Entities;

internal class ScheduleLessonEntity : BaseModelEntity, IEntity<ScheduleLesson>
{
    public Guid GroupId { get; set; }

    public Guid SubjectId { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public WeekParity WeekParity { get; set; }

    public string? Room { get; set; }

    public string? Teacher { get; set; }

    public ScheduleLessonEntity(ScheduleLesson model) : base(model)
    {
        GroupId = model.GroupId;
        SubjectId = model.SubjectId;
        DayOfWeek = model.DayOfWeek;
        StartTime = model.StartTime;
        EndTime = model.EndTime;
        WeekParity = model.WeekParity;
        Room = model.Room;
        Teacher = model.Teacher;
    }

    public ScheduleLessonEntity(
        Guid id,
        Guid groupId,
        Guid subjectId,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        WeekParity weekParity,
        string? room,
        string? teacher,
        DateTime createdAtUtc,
        DateTime updatedAtUtc)
        : base(
            id: id,
            createdAtUtc: createdAtUtc,
            updatedAtUtc: updatedAtUtc)
    {
        GroupId = groupId;
        SubjectId = subjectId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        WeekParity = weekParity;
        Room = room;
        Teacher = teacher;
    }

    public new ScheduleLesson GetModel()
    {
        return new ScheduleLesson(
            id: Id,
            groupId: GroupId,
            subjectId: SubjectId,
            dayOfWeek: DayOfWeek,
            startTime: StartTime,
            endTime: EndTime,
            weekParity: WeekParity,
            room: Room,
            teacher: Teacher,
            createdAtUtc: CreatedAtUtc,
            updatedAtUtc: UpdatedAtUtc);
    }
}
