using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Models;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    private readonly DatabaseService _database;

    public ProfileViewModel(DatabaseService database)
    {
        _database = database;
    }

    public IReadOnlyList<string> ActivityTypes => ActivityCatalog.All;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _ageText = string.Empty;

    [ObservableProperty]
    private string _heightText = string.Empty;

    [ObservableProperty]
    private string _weightText = string.Empty;

    [ObservableProperty]
    private string? _preferredActivity;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            UserProfile profile = await _database.GetProfileAsync();
            Name = profile.Name;
            AgeText = profile.Age?.ToString() ?? string.Empty;
            HeightText = profile.HeightCm?.ToString() ?? string.Empty;
            WeightText = profile.WeightKg?.ToString() ?? string.Empty;
            PreferredActivity = profile.PreferredActivity;
        }
        catch (Exception ex)
        {
            StatusMessage = "Could not load your profile.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            StatusMessage = "Please enter your name.";
            return;
        }

        int? age = null;
        if (!string.IsNullOrWhiteSpace(AgeText))
        {
            if (!int.TryParse(AgeText, out int parsedAge) || parsedAge < 1 || parsedAge > 120)
            {
                StatusMessage = "Age must be a whole number between 1 and 120.";
                return;
            }

            age = parsedAge;
        }

        if (!TryParseOptional(HeightText, 50, 250, out double? height))
        {
            StatusMessage = "Height must be between 50 and 250 cm.";
            return;
        }

        if (!TryParseOptional(WeightText, 20, 400, out double? weight))
        {
            StatusMessage = "Weight must be between 20 and 400 kg.";
            return;
        }

        var profile = new UserProfile
        {
            Name = Name.Trim(),
            Age = age,
            HeightCm = height,
            WeightKg = weight,
            PreferredActivity = PreferredActivity
        };

        try
        {
            await _database.SaveProfileAsync(profile);
            StatusMessage = "Profile saved.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Sorry, your profile could not be saved.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private static bool TryParseOptional(string text, double min, double max, out double? value)
    {
        value = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        if (!double.TryParse(text, out double parsed) || parsed < min || parsed > max)
        {
            return false;
        }

        value = parsed;
        return true;
    }
}