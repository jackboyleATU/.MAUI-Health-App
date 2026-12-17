using HealthTracker181486.Models;
using HealthTracker181486.Services;
using Xunit;

namespace HealthTracker181486.Tests
{
    public class HealthDataServiceTests
    {
        [Fact]
        public async Task DailySummaryAddsUpTodaysIntervals()
        {
            await using var app = await TestApp.WithUserAsync();
            int userId = await app.Profile.GetCurrentUserIdAsync();

            await app.Intervals.InsertAsync(new ActivityInterval { UserId = userId, IntervalStart = TestApp.At(9).ToUniversalTime(), Steps = 1200, CaloriesBurned = 50 });
            await app.Intervals.InsertAsync(new ActivityInterval { UserId = userId, IntervalStart = TestApp.At(17, 30).ToUniversalTime(), Steps = 800, CaloriesBurned = 30 });
            // Yesterday: must not be counted
            await app.Intervals.InsertAsync(new ActivityInterval { UserId = userId, IntervalStart = TestApp.At(9).AddDays(-1).ToUniversalTime(), Steps = 9999 });

            var today = await app.Health.GetDailySummaryAsync(DateTime.Today);

            Assert.Equal(2000, today.Steps);
            Assert.Equal(80, today.CaloriesBurned);
        }

        [Fact]
        public async Task HalfHourSeriesPutsStepsInTheRightSlot()
        {
            await using var app = await TestApp.WithUserAsync();
            int userId = await app.Profile.GetCurrentUserIdAsync();
            await app.Intervals.InsertAsync(new ActivityInterval { UserId = userId, IntervalStart = TestApp.At(10, 30).ToUniversalTime(), Steps = 500 });

            float[] series = await app.Health.GetHalfHourSeriesAsync(DateTime.Today, HealthMetric.Steps);

            Assert.Equal(48, series.Length);
            Assert.Equal(500, series[21]);   // 10:30 is slot 21
            Assert.Equal(500, series.Sum());
        }

        [Fact]
        public async Task SleepCountsForTheDayYouWakeUp()
        {
            await using var app = await TestApp.WithUserAsync();
            int userId = await app.Profile.GetCurrentUserIdAsync();
            await app.Sleep.InsertAsync(new SleepSession
            {
                UserId = userId,
                StartTime = TestApp.At(23).AddDays(-1).ToUniversalTime(),   // 23:00 yesterday
                EndTime = TestApp.At(7).ToUniversalTime()                   // 07:00 today
            });

            Assert.Equal(480, (await app.Health.GetDailySummaryAsync(DateTime.Today)).SleepMinutes);
            Assert.Equal(0, (await app.Health.GetDailySummaryAsync(DateTime.Today.AddDays(-1))).SleepMinutes);
        }

        [Fact]
        public async Task RestingHeartRateNeedsAtLeastTenReadings()
        {
            await using var app = await TestApp.WithUserAsync();
            var heartRate = (await app.Measurements.GetMeasurementTypesAsync()).Single(t => t.Name == "Heart rate");

            for (int i = 0; i < 9; i++)
                await app.Measurements.AddMeasurementAsync(heartRate.Id, 60 + i, TestApp.At(1, i));
            Assert.Null((await app.Health.GetHeartRateDayAsync(DateTime.Today)).Resting);

            await app.Measurements.AddMeasurementAsync(heartRate.Id, 100, TestApp.At(2));
            Assert.Equal(60, (await app.Health.GetHeartRateDayAsync(DateTime.Today)).Resting);   // lowest 10% = the single 60
        }
    }

    public class ExerciseServiceTests
    {
        [Fact]
        public async Task ALoggedWorkoutIsSplitAcrossHalfHourSlots()
        {
            await using var app = await TestApp.WithUserAsync();
            var running = await app.Exercise.GetExerciseTypeAsync("Running");

            // 10:15 to 11:00: 15 minutes in the 10:00 slot, 30 in the 10:30 slot
            var session = await app.Exercise.LogSessionAsync(running!.Id, TestApp.At(10, 15), TimeSpan.FromMinutes(45), 7.5);
            float[] calories = await app.Health.GetHalfHourSeriesAsync(DateTime.Today, HealthMetric.Calories);

            Assert.Equal(514, session.CaloriesBurned);                          // 9.8 × 70 × 0.75 = 514.5 → 514 (banker's rounding)
            Assert.InRange(calories[20], 171, 172);                             // one third
            Assert.InRange(calories[21], 342, 343);                             // two thirds
            Assert.InRange(calories.Sum(), 513, 515);                           // rounding may move one kcal
        }
    }

    public class GoalServiceTests
    {
        [Fact]
        public async Task ANewProfileGetsOneGoalPerType()
        {
            await using var app = await TestApp.WithUserAsync();
            var progress = await app.Goals.GetProgressAsync(DateTime.Today);
            Assert.Equal(3, progress.Count);
        }

        [Fact]
        public async Task SettingAGoalReplacesTheActiveOne()
        {
            await using var app = await TestApp.WithUserAsync();
            var steps = (await app.Goals.GetGoalTypesAsync()).Single(t => t.Name == "Steps");

            await app.Goals.SetGoalAsync(steps.Id, 8000, reminderEnabled: false);
            await app.Goals.SetGoalAsync(steps.Id, 10000, reminderEnabled: false);

            var progress = await app.Goals.GetProgressAsync(DateTime.Today);
            Assert.Equal(3, progress.Count);                                     // still one per type
            Assert.Equal(10000, progress.Single(p => p.Type.Id == steps.Id).Target);
        }

        [Fact]
        public async Task ProgressReflectsTodaysSteps()
        {
            await using var app = await TestApp.WithUserAsync();
            int userId = await app.Profile.GetCurrentUserIdAsync();
            await app.Intervals.InsertAsync(new ActivityInterval { UserId = userId, IntervalStart = TestApp.At(8).ToUniversalTime(), Steps = 3000 });

            var steps = (await app.Goals.GetProgressAsync(DateTime.Today)).Single(p => p.Type.Name == "Steps");

            Assert.Equal(0.5, steps.Fraction, precision: 3);   // 3,000 of the default 6,000
            Assert.False(steps.IsMet);
        }
    }

    public class PersistenceTests
    {
        [Fact]
        public async Task DataSurvivesReopeningTheDatabase()
        {
            await using var first = await TestApp.WithUserAsync();
            var weight = (await first.Measurements.GetMeasurementTypesAsync()).Single(t => t.Name == "Weight");
            await first.Measurements.AddMeasurementAsync(weight.Id, 72.5, TestApp.At(8));

            // "Close the app": close the connection but keep the file
            await (await first.Database.GetConnectionAsync()).CloseAsync();

            // "Reopen the app": brand-new objects on the same file
            var second = new TestApp(first.DatabasePath);
            Assert.Equal("Test User", (await second.Profile.GetCurrentUserAsync())?.Name);
            Assert.Equal(72.5, (await second.Measurements.GetHistoryAsync()).Single().Measurement.Value);
            await (await second.Database.GetConnectionAsync()).CloseAsync();
        }
    }
}