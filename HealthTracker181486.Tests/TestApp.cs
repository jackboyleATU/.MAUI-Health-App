using HealthTracker181486.Data;
using HealthTracker181486.Models;
using HealthTracker181486.Services;
using static SQLite.SQLite3;

namespace HealthTracker181486.Tests
{
    /// <summary>The app's services wired to a throwaway database, as MauiProgram wires them.</summary>
    public sealed class TestApp : IAsyncDisposable
    {
        readonly string _path = Path.Combine(Path.GetTempPath(), $"healthtrack-test-{Guid.NewGuid():N}.db3");

        public HealthDatabase Database { get; }
        public ActivityIntervalRepository Intervals { get; }
        public SleepSessionRepository Sleep { get; }
        public HealthMeasurementRepository Readings { get; }
        public ProfileService Profile { get; }
        public HealthDataService Health { get; }
        public GoalService Goals { get; }
        public ExerciseService Exercise { get; }
        public MeasurementService Measurements { get; }

        public TestApp(string? path = null)
        {
            if (path is not null) _path = path;
            Database = new HealthDatabase(_path);

            // If your repository constructors differ, match them to MauiProgram
            var goals = new GoalRepository(Database);
            Intervals = new ActivityIntervalRepository(Database);
            Sleep = new SleepSessionRepository(Database);
            Readings = new HealthMeasurementRepository(Database);

            Profile = new ProfileService(Database, new Repository<User>(Database), new Repository<GoalType>(Database), goals);
            Health = new HealthDataService(Profile, Intervals, Sleep, Readings, new Repository<MeasurementType>(Database));
            Goals = new GoalService(Profile, goals, new Repository<GoalType>(Database), Health);
            Exercise = new ExerciseService(Profile, new ExerciseSessionRepository(Database), new Repository<ExerciseType>(Database), Intervals);
            Measurements = new MeasurementService(Profile, Readings, new Repository<MeasurementType>(Database));
        }

        public string DatabasePath => _path;

        /// <summary>A fresh database with one 70 kg user and default goals, but no sample data.</summary>
        public static async Task<TestApp> WithUserAsync()
        {
            var app = new TestApp();
            await app.Profile.CreateProfileAsync(new User
            {
                Name = "Test User",
                Email = "test@example.com",
                DateOfBirth = new DateTime(2004, 10, 19),
                HeightCm = 180,
                WeightKg = 70
            }, generateSampleData: false);
            return app;
        }

        /// <summary>A local time today, e.g. At(10, 30).</summary>
        public static DateTime At(int hour, int minute = 0) => DateTime.Today.AddHours(hour).AddMinutes(minute);

        public async ValueTask DisposeAsync()
        {
            var connection = await Database.GetConnectionAsync();
            await connection.CloseAsync();
            try { File.Delete(_path); } catch (IOException) { /* temp file; Windows may still hold it briefly */ }
        }
    }
}