namespace HealthTrackerL00184357.Models;

public record TrendData(
    int ActiveMinutes,
    int Workouts,
    double AverageSteps,
    double AverageWaterMl,
    IReadOnlyList<ChartPoint> Steps,
    IReadOnlyList<ChartPoint> Minutes,
    IReadOnlyList<ChartPoint> Weight);