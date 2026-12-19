using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Models;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

public partial class StatisticsViewModel : ObservableObject
{
    private readonly DatabaseService _database;
    private readonly SummaryService _summaryService;

    public StatisticsViewModel(DatabaseService database, SummaryService summaryService)
    {
        _database = database;
        _summaryService = summaryService;
    }

    [ObservableProperty]
    private TrendData? _trends;

    [ObservableProperty]
    private string _activeMinutesText = "0";

    [ObservableProperty]
    private string _workoutsText = "0";

    [ObservableProperty]
    private string _averageStepsText = "0";

    [ObservableProperty]
    private string _averageWaterText = "0 ml";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            TrendData data = await _summaryService.GetTrendsAsync();

            ActiveMinutesText = data.ActiveMinutes.ToString("N0");
            WorkoutsText = data.Workouts.ToString();
            AverageStepsText = data.AverageSteps.ToString("N0");
            AverageWaterText = $"{data.AverageWaterMl:N0} ml";
            Trends = data;
        }
        catch (Exception ex)
        {
            StatusMessage = "Could not load your statistics.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task AddDemoDataAsync()
    {
        try
        {
            await _database.SeedDemoDataAsync();
            await LoadAsync();
            StatusMessage = "Demo data added.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Could not add demo data.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }
}