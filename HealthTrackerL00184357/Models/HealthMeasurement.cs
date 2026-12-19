using SQLite;

namespace HealthTrackerL00184357.Models;
public class HealthMeasurement
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string MeasurementType { get; set; } = string.Empty;

    public double Value { get; set; }

    public string Unit { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; } = DateTime.Now;

    [Ignore]
    public string Summary => $"{Value:0.##} {Unit}";
}