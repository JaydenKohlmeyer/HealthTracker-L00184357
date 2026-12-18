using HealthTrackerL00184357.Models;
using SQLite;

namespace HealthTrackerL00184357.Services;

/// <summary>
/// Provides access to the local SQLite database used by HealthTrack.
/// </summary>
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
}