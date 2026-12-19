namespace HealthTrackerL00184357.Services;

public class SettingsService
{
    private const string RemindersKey = "reminders_enabled";
    private const string GoalNotificationsKey = "goal_notifications_enabled";

    public bool RemindersEnabled
    {
        get => Preferences.Default.Get(RemindersKey, false);
        set => Preferences.Default.Set(RemindersKey, value);
    }

    public bool GoalNotificationsEnabled
    {
        get => Preferences.Default.Get(GoalNotificationsKey, false);
        set => Preferences.Default.Set(GoalNotificationsKey, value);
    }
}