using SQLite;

namespace HealthTrackerL00184357.Models;

/// <summary>
/// A single recorded exercise session, stored in the local SQLite database.
/// </summary>
public class ActivityRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string ActivityType { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public double? DistanceKm { get; set; }

    public DateTime RecordedAt { get; set; } = DateTime.Now;

    /// <summary>Text shown in the history list (not stored in the database).</summary>
    [Ignore]
    public string Summary => DistanceKm is > 0
        ? $"{DurationMinutes} min · {DistanceKm:0.##} km"
        : $"{DurationMinutes} min";
}