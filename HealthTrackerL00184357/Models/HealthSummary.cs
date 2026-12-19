namespace HealthTrackerL00184357.Models;

public record HealthSummary(
    double StepsToday,
    double WaterTodayMl,
    int ExerciseMinutesThisWeek,
    int WorkoutsThisWeek,
    double? LatestWeightKg);