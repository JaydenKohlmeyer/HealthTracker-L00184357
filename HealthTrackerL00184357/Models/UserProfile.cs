using SQLite;

namespace HealthTrackerL00184357.Models;

public class UserProfile
{
    [PrimaryKey]
    public int Id { get; set; } = 1;

    public string Name { get; set; } = string.Empty;

    public int? Age { get; set; }

    public double? HeightCm { get; set; }

    public double? WeightKg { get; set; }

    public string? PreferredActivity { get; set; }
}