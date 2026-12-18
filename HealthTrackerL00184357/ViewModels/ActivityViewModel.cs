using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Models;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

/// <summary>
/// Logic for recording, listing and deleting exercise activities.
/// </summary>
public partial class ActivityViewModel : ObservableObject
{
    private readonly DatabaseService _database;

    public ActivityViewModel(DatabaseService database)
    {
        _database = database;
    }

    public List<string> ActivityTypes { get; } =
        ["Walking", "Running", "Cycling", "Swimming", "Gym workout"];

    public ObservableCollection<ActivityRecord> Activities { get; } = [];

    [ObservableProperty]
    private string? _selectedActivityType;

    [ObservableProperty]
    private string _durationText = string.Empty;

    [ObservableProperty]
    private string _distanceText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var items = await _database.GetActivitiesAsync();
            Activities.Clear();
            foreach (var item in items)
            {
                Activities.Add(item);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = "Could not load your activities.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrEmpty(SelectedActivityType))
        {
            StatusMessage = "Please select an activity.";
            return;
        }

        if (!int.TryParse(DurationText, out int duration) || duration <= 0)
        {
            StatusMessage = "Enter a duration greater than zero.";
            return;
        }

        double? distance = null;
        if (!string.IsNullOrWhiteSpace(DistanceText))
        {
            if (!double.TryParse(DistanceText, out double parsed) || parsed < 0)
            {
                StatusMessage = "Distance must be a number of zero or more.";
                return;
            }

            distance = parsed;
        }

        var record = new ActivityRecord
        {
            ActivityType = SelectedActivityType,
            DurationMinutes = duration,
            DistanceKm = distance,
            RecordedAt = DateTime.Now
        };

        try
        {
            await _database.SaveActivityAsync(record);
            Activities.Insert(0, record);

            SelectedActivityType = null;
            DurationText = string.Empty;
            DistanceText = string.Empty;
            StatusMessage = "Activity saved.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Sorry, the activity could not be saved.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(ActivityRecord? record)
    {
        if (record is null)
        {
            return;
        }

        bool confirmed = await Shell.Current.DisplayAlertAsync(
            "Delete activity",
            $"Delete {record.ActivityType} ({record.Summary})?",
            "Delete",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        try
        {
            await _database.DeleteActivityAsync(record);
            Activities.Remove(record);
            StatusMessage = "Activity deleted.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Sorry, the activity could not be deleted.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }
}