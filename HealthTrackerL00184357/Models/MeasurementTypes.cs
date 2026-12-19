namespace HealthTrackerL00184357.Models;

public static class MeasurementTypes
{
    public const string Weight = "Weight";
    public const string HeartRate = "Resting heart rate";
    public const string Water = "Water intake";
    public const string Steps = "Steps";

    public static (double Min, double Max) GetRange(string type) => type switch
    {
        Steps => (1, 100000),
        Weight => (20, 400),
        HeartRate => (20, 250),
        Water => (1, 10000),
        _ => (0, double.MaxValue)
    };
}