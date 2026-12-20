using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly DatabaseService _database;

    public SettingsViewModel(DatabaseService database)
    {
        _database = database;
    }

    [ObservableProperty]
    private string _statusMessage = string.Empty;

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