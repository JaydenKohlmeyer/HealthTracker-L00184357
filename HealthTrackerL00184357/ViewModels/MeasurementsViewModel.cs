using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackerL00184357.Models;
using HealthTrackerL00184357.Services;

namespace HealthTrackerL00184357.ViewModels;

public partial class MeasurementsViewModel : ObservableObject
{
    private readonly DatabaseService _database;

    public MeasurementsViewModel(DatabaseService database)
    {
        _database = database;
    }

    public ObservableCollection<HealthMeasurement> Measurements { get; } = [];

    [ObservableProperty]
    private string _stepsText = string.Empty;

    [ObservableProperty]
    private string _weightText = string.Empty;

    [ObservableProperty]
    private string _heartRateText = string.Empty;

    [ObservableProperty]
    private string _waterText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var items = await _database.GetMeasurementsAsync();
            Measurements.Clear();
            foreach (var item in items)
            {
                Measurements.Add(item);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = "Could not load your measurements.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(StepsText) &&
            string.IsNullOrWhiteSpace(WeightText) &&
            string.IsNullOrWhiteSpace(HeartRateText) &&
            string.IsNullOrWhiteSpace(WaterText))
        {
            StatusMessage = "Please enter at least one measurement.";
            return;
        }

        var records = new List<HealthMeasurement>();
        DateTime now = DateTime.Now;

        if (!TryAdd(records, MeasurementTypes.Steps, StepsText, "steps", now) ||
            !TryAdd(records, MeasurementTypes.Weight, WeightText, "kg", now) ||
            !TryAdd(records, MeasurementTypes.HeartRate, HeartRateText, "bpm", now) ||
            !TryAdd(records, MeasurementTypes.Water, WaterText, "ml", now))
        {
            return;
        }

        try
        {
            await _database.SaveMeasurementsAsync(records);

            // Insert in reverse so the newest appear at the top of the list.
            foreach (var record in Enumerable.Reverse(records))
            {
                Measurements.Insert(0, record);
            }

            StepsText = string.Empty;
            WeightText = string.Empty;
            HeartRateText = string.Empty;
            WaterText = string.Empty;
            StatusMessage = "Measurement saved.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Sorry, the measurement could not be saved.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task EditAsync(HealthMeasurement? measurement)
    {
        if (measurement is null)
        {
            return;
        }

        (double min, double max) = MeasurementTypes.GetRange(measurement.MeasurementType);

        string? input = await Shell.Current.DisplayPromptAsync(
            $"Edit {measurement.MeasurementType.ToLower()}",
            $"New value in {measurement.Unit} (between {min:0.##} and {max:0.##}):",
            accept: "Update",
            cancel: "Cancel",
            keyboard: Keyboard.Numeric,
            initialValue: measurement.Value.ToString());

        if (input is null)
        {
            return;
        }

        if (!double.TryParse(input, out double value) || value < min || value > max)
        {
            StatusMessage = $"{measurement.MeasurementType} must be between {min:0.##} and {max:0.##} {measurement.Unit}.";
            return;
        }

        var updated = new HealthMeasurement
        {
            Id = measurement.Id,
            MeasurementType = measurement.MeasurementType,
            Value = value,
            Unit = measurement.Unit,
            RecordedAt = measurement.RecordedAt
        };

        try
        {
            await _database.UpdateMeasurementAsync(updated);

            int index = Measurements.IndexOf(measurement);
            if (index >= 0)
            {
                Measurements[index] = updated;
            }

            StatusMessage = "Measurement updated.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Sorry, the measurement could not be updated.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(HealthMeasurement? measurement)
    {
        if (measurement is null)
        {
            return;
        }

        bool confirmed = await Shell.Current.DisplayAlertAsync(
            "Delete measurement",
            $"Delete {measurement.MeasurementType} ({measurement.Summary})?",
            "Delete",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        try
        {
            await _database.DeleteMeasurementAsync(measurement);
            Measurements.Remove(measurement);
            StatusMessage = "Measurement deleted.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Sorry, the measurement could not be deleted.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private bool TryAdd(List<HealthMeasurement> records, string type, string text,
        string unit, DateTime recordedAt)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        (double min, double max) = MeasurementTypes.GetRange(type);

        if (!double.TryParse(text, out double value) || value < min || value > max)
        {
            StatusMessage = $"{type} must be a number between {min:0.##} and {max:0.##} {unit}.";
            return false;
        }

        records.Add(new HealthMeasurement
        {
            MeasurementType = type,
            Value = value,
            Unit = unit,
            RecordedAt = recordedAt
        });
        return true;
    }
}