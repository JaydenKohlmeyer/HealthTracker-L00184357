using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Models;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

public partial class ActivityViewModel : ObservableObject
{
    private readonly DatabaseService _database;
    private ActivityRecord? _editing;

    public ActivityViewModel(DatabaseService database)
    {
        _database = database;
    }

    /// This here is raised when a record is loaded into the form so the page can scroll up to it
    public event EventHandler? EditStarted;

    public IReadOnlyList<string> ActivityTypes => ActivityCatalog.All;

    public ObservableCollection<ActivityRecord> Activities { get; } = [];

    public string SaveButtonText => IsEditing ? "Update Activity" : "Save Activity";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    private bool _isEditing;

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
    private void Edit(ActivityRecord? record)
    {
        if (record is null)
        {
            return;
        }

        _editing = record;
        SelectedActivityType = record.ActivityType;
        DurationText = record.DurationMinutes.ToString();
        DistanceText = record.DistanceKm?.ToString() ?? string.Empty;
        IsEditing = true;
        StatusMessage = "Editing activity. Change the details and press Update.";
        EditStarted?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void CancelEdit()
    {
        ResetForm();
        StatusMessage = "Edit cancelled.";
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrEmpty(SelectedActivityType))
        {
            StatusMessage = "Please select an activity.";
            return;
        }

        if (!int.TryParse(DurationText, out int duration) || duration <= 0 || duration > 1440)
        {
            StatusMessage = "Enter a duration between 1 and 1440 minutes.";
            return;
        }

        double? distance = null;
        if (!string.IsNullOrWhiteSpace(DistanceText))
        {
            if (!double.TryParse(DistanceText, out double parsed) || parsed < 0 || parsed > 1000)
            {
                StatusMessage = "Distance must be between 0 and 1000 km.";
                return;
            }

            distance = parsed;
        }

        bool wasEditing = _editing is not null;

        var record = new ActivityRecord
        {
            Id = _editing?.Id ?? 0,
            ActivityType = SelectedActivityType,
            DurationMinutes = duration,
            DistanceKm = distance,
            RecordedAt = _editing?.RecordedAt ?? DateTime.Now
        };

        try
        {
            await _database.SaveActivityAsync(record);

            int index = _editing is null ? -1 : Activities.IndexOf(_editing);
            if (index >= 0)
            {
                Activities[index] = record;
            }
            else
            {
                Activities.Insert(0, record);
            }

            ResetForm();
            StatusMessage = wasEditing ? "Activity updated." : "Activity saved.";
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

            if (_editing?.Id == record.Id)
            {
                ResetForm();
            }

            StatusMessage = "Activity deleted.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Sorry, the activity could not be deleted.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private void ResetForm()
    {
        _editing = null;
        IsEditing = false;
        SelectedActivityType = null;
        DurationText = string.Empty;
        DistanceText = string.Empty;
    }
}