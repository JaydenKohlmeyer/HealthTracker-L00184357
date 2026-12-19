using Microsoft.Extensions.Logging;
using HealthTrackerL00184357.Services;
using HealthTrackerL00184357.ViewModels;
using HealthTrackerL00184357.Views;

namespace HealthTrackerL00184357
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddTransient<ActivityViewModel>();
            builder.Services.AddTransient<ActivityPage>();

            builder.Services.AddTransient<MeasurementsViewModel>();
            builder.Services.AddTransient<MeasurementsPage>();

            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<GoalsViewModel>();
            builder.Services.AddTransient<GoalsPage>();

            builder.Services.AddSingleton<SummaryService>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardPage>();

            builder.Services.AddTransient<StatisticsViewModel>();
            builder.Services.AddTransient<StatisticsPage>();

            builder.Services.AddSingleton<SettingsService>();
            builder.Services.AddTransient<SettingsViewModel>();
            builder.Services.AddTransient<SettingsPage>();

            return builder.Build();
        }
    }
}
