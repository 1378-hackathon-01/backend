using System.Text.Json.Serialization;
using Thon.Core.Models;

namespace Thon.Web.Entities.Institution;

public class InstitutionScheduleLessonPost
{
    public Guid SubjectId { get; set; }

    /// <summary>
    /// День недели по ISO 8601: 1 — понедельник, 7 — воскресенье.
    /// </summary>
    public int DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter<WeekParity>))]
    public WeekParity WeekParity { get; set; } = WeekParity.Every;

    public string? Room { get; set; }

    public string? Teacher { get; set; }
}
