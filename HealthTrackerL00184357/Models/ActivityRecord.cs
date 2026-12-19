using SQLite;

namespace HealthTrackerL00184357.Models;

public class ActivityRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string ActivityType { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public double? DistanceKm { get; set; }

    public DateTime RecordedAt { get; set; } = DateTime.Now;

    [Ignore]
    public string Summary => DistanceKm is > 0
        ? $"{DurationMinutes} min · {DistanceKm:0.##} km"
        : $"{DurationMinutes} min";
}