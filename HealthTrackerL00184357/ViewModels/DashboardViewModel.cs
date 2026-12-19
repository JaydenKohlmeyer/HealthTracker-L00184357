using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Models;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly DatabaseService _database;
    private readonly SummaryService _summaryService;

    public DashboardViewModel(DatabaseService database, SummaryService summaryService)
    {
        _database = database;
        _summaryService = summaryService;
    }

    [ObservableProperty]
    private string _greeting = "Welcome";

    [ObservableProperty]
    private string _stepsText = "0";

    [ObservableProperty]
    private string _stepsGoalText = string.Empty;

    [ObservableProperty]
    private double _stepsProgress;

    [ObservableProperty]
    private string _waterText = "0 ml";

    [ObservableProperty]
    private string _waterGoalText = string.Empty;

    [ObservableProperty]
    private double _waterProgress;

    [ObservableProperty]
    private string _exerciseText = "0 min";

    [ObservableProperty]
    private string _exerciseGoalText = string.Empty;

    [ObservableProperty]
    private double _exerciseProgress;

    [ObservableProperty]
    private string _workoutsText = string.Empty;

    [ObservableProperty]
    private string _weightText = "No weight recorded yet";

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            UserProfile profile = await _database.GetProfileAsync();
            GoalSettings goals = await _database.GetGoalsAsync();
            HealthSummary summary = await _summaryService.GetSummaryAsync();

            Greeting = BuildGreeting(profile.Name);

            StepsText = $"{summary.StepsToday:N0}";
            StepsGoalText = $"Goal: {goals.DailySteps:N0} steps";
            StepsProgress = Fraction(summary.StepsToday, goals.DailySteps);

            WaterText = $"{summary.WaterTodayMl:N0} ml";
            WaterGoalText = $"Goal: {goals.DailyWaterMl:N0} ml";
            WaterProgress = Fraction(summary.WaterTodayMl, goals.DailyWaterMl);

            ExerciseText = $"{summary.ExerciseMinutesThisWeek} min";
            ExerciseGoalText = $"Goal: {goals.WeeklyExerciseMinutes} min this week";
            ExerciseProgress = Fraction(summary.ExerciseMinutesThisWeek, goals.WeeklyExerciseMinutes);
            WorkoutsText = summary.WorkoutsThisWeek == 1
                ? "1 workout this week"
                : $"{summary.WorkoutsThisWeek} workouts this week";

            WeightText = summary.LatestWeightKg is double kg
                ? $"{kg:0.#} kg"
                : "No weight recorded yet";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private static Task GoToActivityAsync() => Shell.Current.GoToAsync("//ActivityPage");

    [RelayCommand]
    private static Task GoToMeasurementsAsync() => Shell.Current.GoToAsync("//MeasurementsPage");

    private static double Fraction(double current, double goal) =>
        goal > 0 ? Math.Min(1, current / goal) : 0;

    private static string BuildGreeting(string name)
    {
        int hour = DateTime.Now.Hour;
        string period = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";
        return string.IsNullOrWhiteSpace(name) ? period : $"{period}, {name}";
    }
}