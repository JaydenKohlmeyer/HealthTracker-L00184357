using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Models;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

public partial class GoalsViewModel : ObservableObject
{
    private readonly DatabaseService _database;
    private readonly SummaryService _summaryService;
    private GoalSettings _goals = new();

    public GoalsViewModel(DatabaseService database, SummaryService summaryService)
    {
        _database = database;
        _summaryService = summaryService;
    }

    public ObservableCollection<GoalProgress> ProgressItems { get; } = [];

    [ObservableProperty]
    private string _dailyStepsText = string.Empty;

    [ObservableProperty]
    private string _weeklyMinutesText = string.Empty;

    [ObservableProperty]
    private string _dailyWaterText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            _goals = await _database.GetGoalsAsync();
            DailyStepsText = _goals.DailySteps.ToString();
            WeeklyMinutesText = _goals.WeeklyExerciseMinutes.ToString();
            DailyWaterText = _goals.DailyWaterMl.ToString();
            await RefreshProgressAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = "Could not load your goals.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!TryParseGoal(DailyStepsText, "Daily steps", 100000, out int steps) ||
            !TryParseGoal(WeeklyMinutesText, "Weekly exercise minutes", 5000, out int minutes) ||
            !TryParseGoal(DailyWaterText, "Daily water", 10000, out int water))
        {
            return;
        }

        var updated = new GoalSettings
        {
            DailySteps = steps,
            WeeklyExerciseMinutes = minutes,
            DailyWaterMl = water
        };

        try
        {
            await _database.SaveGoalsAsync(updated);
            _goals = updated;
            await RefreshProgressAsync();
            StatusMessage = "Goals saved.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Sorry, your goals could not be saved.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private bool TryParseGoal(string text, string name, int max, out int value)
    {
        if (!int.TryParse(text, out value) || value <= 0 || value > max)
        {
            StatusMessage = $"{name} must be a whole number between 1 and {max:N0}.";
            return false;
        }

        return true;
    }

    private async Task RefreshProgressAsync()
    {
        HealthSummary summary = await _summaryService.GetSummaryAsync();

        ProgressItems.Clear();
        ProgressItems.Add(Build("DAILY STEPS", "steps.png", summary.StepsToday, _goals.DailySteps, "steps", "daily"));
        ProgressItems.Add(Build("WEEKLY EXERCISE", "activity.png", summary.ExerciseMinutesThisWeek, _goals.WeeklyExerciseMinutes, "minutes", "weekly"));
        ProgressItems.Add(Build("DAILY WATER", "water.png", summary.WaterTodayMl, _goals.DailyWaterMl, "ml", "daily"));
    }

    private static GoalProgress Build(string title, string icon, double current,
    double goal, string unit, string period)
    {
        double fraction = goal > 0 ? current / goal : 0;
        return new GoalProgress(
            title,
            icon,
            $"{current:N0} / {goal:N0} {unit}",
            Math.Min(1, fraction),
            $"{fraction:P0} of {period} goal");
    }
}