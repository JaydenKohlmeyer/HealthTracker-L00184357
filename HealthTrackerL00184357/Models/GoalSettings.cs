using SQLite;

namespace HealthTrackerL00184357.Models;

public class GoalSettings
{
    [PrimaryKey]
    public int Id { get; set; } = 1;

    public int DailySteps { get; set; } = 8000;

    public int WeeklyExerciseMinutes { get; set; } = 150;

    public int DailyWaterMl { get; set; } = 2000;
}