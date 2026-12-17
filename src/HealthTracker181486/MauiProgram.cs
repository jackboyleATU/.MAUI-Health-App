using CommunityToolkit.Maui;
using HealthTracker181486.Data;
using HealthTracker181486.Services;
using HealthTracker181486.View;
using HealthTracker181486.ViewModels;
using Microsoft.Extensions.Logging;

namespace HealthTracker181486
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton(_ => new HealthDatabase(Path.Combine(FileSystem.AppDataDirectory, "HealthTrack.db3")));

            builder.Services.AddSingleton(typeof(IRepository<>), typeof(Repository<>));

            builder.Services.AddSingleton<ActivityIntervalRepository>();
            builder.Services.AddSingleton<ExerciseSessionRepository>();
            builder.Services.AddSingleton<GoalRepository>();
            builder.Services.AddSingleton<HealthMeasurementRepository>();
            builder.Services.AddSingleton<SleepSessionRepository>();

            builder.Services.AddSingleton<IPreferences>(Preferences.Default);
            builder.Services.AddSingleton<ISettingsService, SettingsService>();
            builder.Services.AddSingleton<IProfileService, ProfileService>();
            builder.Services.AddSingleton<IHealthDataService, HealthDataService>();
            builder.Services.AddSingleton<IGoalService, GoalService>();
            builder.Services.AddSingleton<IExerciseService, ExerciseService>();
            builder.Services.AddSingleton<IMeasurementService, MeasurementService>();
            builder.Services.AddSingleton<IExportService, ExportService>();


            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<EditProfile>();
            builder.Services.AddTransient<ProfileFormViewModel>();
            builder.Services.AddTransient<Profile>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<MetricDetailPage>();
            builder.Services.AddTransient<MetricDetailViewModel>();
            builder.Services.AddTransient<Goals>();
            builder.Services.AddTransient<GoalsViewModel>();
            builder.Services.AddTransient<SetGoal>();
            builder.Services.AddTransient<SetGoalViewModel>();
            builder.Services.AddTransient<ExerciseList>();
            builder.Services.AddTransient<ExerciseHistoryViewModel>();
            builder.Services.AddTransient<AddExercise>();
            builder.Services.AddTransient<AddExerciseViewModel>();
            builder.Services.AddTransient<ExerciseActive>();
            builder.Services.AddTransient<ExerciseActiveViewModel>();
            builder.Services.AddTransient<LogWorkout>();
            builder.Services.AddTransient<LogWorkoutViewModel>();
            builder.Services.AddTransient<Measurements>();
            builder.Services.AddTransient<MeasurementsViewModel>();
            builder.Services.AddTransient<AddMeasurement>();
            builder.Services.AddTransient<AddMeasurementViewModel>();
            builder.Services.AddTransient<Trends>();
            builder.Services.AddTransient<TrendsViewModel>();
            builder.Services.AddTransient<Settings>();
            builder.Services.AddTransient<SettingsViewModel>();

            return builder.Build();
        }
    }
}
