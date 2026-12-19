using HealthTrackerL00184357.Models;
using SQLite;

namespace HealthTrackerL00184357.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    private async Task InitAsync()
    {
        if (_database is not null)
        {
            return;
        }

        string path = Path.Combine(FileSystem.AppDataDirectory, "healthtrack.db3");
        _database = new SQLiteAsyncConnection(path);
        await _database.CreateTableAsync<ActivityRecord>();
        await _database.CreateTableAsync<HealthMeasurement>();
        await _database.CreateTableAsync<UserProfile>();
        await _database.CreateTableAsync<GoalSettings>();
    }

    public async Task<List<ActivityRecord>> GetActivitiesAsync()
    {
        await InitAsync();
        return await _database!.Table<ActivityRecord>()
            .OrderByDescending(a => a.RecordedAt)
            .ToListAsync();
    }

    public async Task SaveActivityAsync(ActivityRecord activity)
    {
        await InitAsync();

        if (activity.Id == 0)
        {
            await _database!.InsertAsync(activity);
        }
        else
        {
            await _database!.UpdateAsync(activity);
        }
    }

    public async Task DeleteActivityAsync(ActivityRecord activity)
    {
        await InitAsync();
        await _database!.DeleteAsync(activity);
    }

    public async Task<List<HealthMeasurement>> GetMeasurementsAsync()
    {
        await InitAsync();
        return await _database!.Table<HealthMeasurement>()
            .OrderByDescending(m => m.RecordedAt)
            .ToListAsync();
    }

    public async Task SaveMeasurementsAsync(IEnumerable<HealthMeasurement> measurements)
    {
        await InitAsync();
        await _database!.InsertAllAsync(measurements);
    }

    public async Task DeleteMeasurementAsync(HealthMeasurement measurement)
    {
        await InitAsync();
        await _database!.DeleteAsync(measurement);
    }

    public async Task<UserProfile> GetProfileAsync()
    {
        await InitAsync();
        return await _database!.Table<UserProfile>().FirstOrDefaultAsync() ?? new UserProfile();
    }

    public async Task SaveProfileAsync(UserProfile profile)
    {
        await InitAsync();
        profile.Id = 1;
        await _database!.InsertOrReplaceAsync(profile);
    }

    public async Task<GoalSettings> GetGoalsAsync()
    {
        await InitAsync();
        return await _database!.Table<GoalSettings>().FirstOrDefaultAsync() ?? new GoalSettings();
    }

    public async Task SaveGoalsAsync(GoalSettings goals)
    {
        await InitAsync();
        goals.Id = 1;
        await _database!.InsertOrReplaceAsync(goals);
    }

    /// 7 days sample data
    public async Task SeedDemoDataAsync()
    {
        await InitAsync();

        int[] steps = [6200, 8400, 5100, 9300, 7600, 4800, 7100];
        int[] water = [1600, 2100, 1400, 2300, 1900, 1200, 1800];
        int[] minutes = [30, 0, 45, 20, 60, 0, 35];
        string[] types = ["Walking", "Running", "Cycling", "Walking", "Gym workout", "Walking", "Swimming"];
        double[] weights = [74.2, 74.0, 73.8, 73.9, 73.5, 73.2, 73.0];

        var measurements = new List<HealthMeasurement>();
        var activities = new List<ActivityRecord>();

        for (int i = 0; i < 7; i++)
        {
            DateTime day = DateTime.Today.AddDays(i - 6).AddHours(9);

            measurements.Add(new HealthMeasurement { MeasurementType = MeasurementTypes.Steps, Value = steps[i], Unit = "steps", RecordedAt = day });
            measurements.Add(new HealthMeasurement { MeasurementType = MeasurementTypes.Water, Value = water[i], Unit = "ml", RecordedAt = day });
            measurements.Add(new HealthMeasurement { MeasurementType = MeasurementTypes.Weight, Value = weights[i], Unit = "kg", RecordedAt = day });

            if (minutes[i] > 0)
            {
                activities.Add(new ActivityRecord
                {
                    ActivityType = types[i],
                    DurationMinutes = minutes[i],
                    DistanceKm = types[i] == "Gym workout" ? null : Math.Round(minutes[i] / 12.0, 1),
                    RecordedAt = day.AddHours(1)
                });
            }
        }

        await _database!.InsertAllAsync(measurements);
        await _database.InsertAllAsync(activities);
    }

    public async Task ClearAllDataAsync()
    {
        await InitAsync();
        await _database!.DeleteAllAsync<ActivityRecord>();
        await _database.DeleteAllAsync<HealthMeasurement>();
        await _database.DeleteAllAsync<UserProfile>();
        await _database.DeleteAllAsync<GoalSettings>();
    }

    public async Task UpdateMeasurementAsync(HealthMeasurement measurement)
    {
        await InitAsync();
        await _database!.UpdateAsync(measurement);
    }
}