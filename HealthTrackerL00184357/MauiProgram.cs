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

            return builder.Build();
        }
    }
}
