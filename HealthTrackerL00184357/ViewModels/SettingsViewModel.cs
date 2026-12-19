using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settings;
    private readonly DatabaseService _database;

    public SettingsViewModel(SettingsService settings, DatabaseService database)
    {
        _settings = settings;
        _database = database;

        // Assign the fields directly so loading does not trigger the change handlers.
        _remindersEnabled = settings.RemindersEnabled;
        _goalNotificationsEnabled = settings.GoalNotificationsEnabled;
    }

    [ObservableProperty]
    private bool _remindersEnabled;

    [ObservableProperty]
    private bool _goalNotificationsEnabled;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    partial void OnRemindersEnabledChanged(bool value)
    {
        _settings.RemindersEnabled = value;
        StatusMessage = "Preference saved.";
    }

    partial void OnGoalNotificationsEnabledChanged(bool value)
    {
        _settings.GoalNotificationsEnabled = value;
        StatusMessage = "Preference saved.";
    }

    [RelayCommand]
    private async Task AddDemoDataAsync()
    {
        try
        {
            await _database.SeedDemoDataAsync();
            StatusMessage = "Demo data added.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Could not add demo data.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task ClearDataAsync()
    {
        bool confirmed = await Shell.Current.DisplayAlertAsync(
            "Delete all data",
            "This permanently deletes your profile, goals, measurements and activities from this device. This cannot be undone.",
            "Delete everything",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        try
        {
            await _database.ClearAllDataAsync();
            StatusMessage = "All data deleted.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Could not delete your data.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }
}