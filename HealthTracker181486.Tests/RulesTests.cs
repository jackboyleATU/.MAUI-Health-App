using HealthTracker181486.Models;
using HealthTracker181486.Services;
using Xunit;
using static SQLite.SQLite3;

namespace HealthTracker181486.Tests
{
    public class GoalTargetTests
    {
        static readonly GoalType Steps = new() { Name = "Steps", Unit = "steps", MinTarget = 1000, MaxTarget = 50000, DefaultTarget = 6000 };
        static readonly GoalType Sleep = new() { Name = "Sleep", Unit = "minutes", MinTarget = 60, MaxTarget = 720, DefaultTarget = 420 };

        [Fact]
        public void SleepIsTypedInHoursAndStoredInMinutes()
        {
            var (target, error) = GoalService.ParseTarget(Sleep, "7.5");
            Assert.Equal(450, target);
            Assert.Null(error);
        }

        [Theory]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("6000.5")]   // steps must be whole
        [InlineData("999")]      // below the minimum
        [InlineData("50001")]    // above the maximum
        public void InvalidStepTargetsAreRejected(string input)
        {
            var (target, error) = GoalService.ParseTarget(Steps, input);
            Assert.Null(target);
            Assert.False(string.IsNullOrEmpty(error));
        }

        [Theory]
        [InlineData("1000")]
        [InlineData("50000")]
        public void BoundaryTargetsAreAllowed(string input) =>
            Assert.NotNull(GoalService.ParseTarget(Steps, input).Target);

        [Fact]
        public void TargetsAreFormattedInTheUsersUnits()
        {
            Assert.Equal("7.5 hours", GoalService.FormatTarget(Sleep, 450));
            Assert.Equal("6,000 steps", GoalService.FormatTarget(Steps, 6000));
        }
    }

    public class ExerciseRuleTests
    {
        static readonly ExerciseType Running = new() { Name = "Running", MetValue = 9.8, TracksDistance = true };
        static readonly ExerciseType Football = new() { Name = "Football", MetValue = 7.0, TracksDistance = false };
        static readonly DateTime Now = new(2026, 12, 15, 18, 0, 0);

        [Fact]
        public void CaloriesUseTheMetFormula() =>
            // 9.8 MET × 70 kg × 0.5 h = 343
            Assert.Equal(343, ExerciseService.EstimateCalories(9.8, 70, TimeSpan.FromMinutes(30)));

        [Fact]
        public void AValidWorkoutHasNoErrors() =>
            Assert.Empty(ExerciseService.ValidateSession(Running, Now.AddHours(-2), TimeSpan.FromMinutes(30), 5, Now));

        [Fact]
        public void AWorkoutCannotStartInTheFuture() =>
            Assert.Contains("Start", ExerciseService.ValidateSession(Running, Now.AddMinutes(5), TimeSpan.FromMinutes(30), null, Now).Keys);

        [Theory]
        [InlineData(0.5)]
        [InlineData(13 * 60)]
        public void DurationMustBeBetweenOneMinuteAndTwelveHours(double minutes) =>
            Assert.Contains("Duration", ExerciseService.ValidateSession(Running, Now.AddDays(-1), TimeSpan.FromMinutes(minutes), null, Now).Keys);

        [Fact]
        public void DistanceIsOnlyCheckedForExercisesThatTrackIt()
        {
            Assert.Contains("Distance", ExerciseService.ValidateSession(Running, Now.AddHours(-1), TimeSpan.FromMinutes(30), 500, Now).Keys);
            Assert.Empty(ExerciseService.ValidateSession(Football, Now.AddHours(-1), TimeSpan.FromMinutes(30), 500, Now));
        }
    }

    public class MeasurementRuleTests
    {
        static readonly MeasurementType Weight = new() { Name = "Weight", Unit = "kg", MinValue = 20, MaxValue = 300 };
        static readonly DateTime Now = new(2026, 12, 15, 18, 0, 0);

        [Theory]
        [InlineData(19.9)]
        [InlineData(300.1)]
        public void ValuesOutsideTheTypesRangeAreRejected(double value) =>
            Assert.Contains("Value", MeasurementService.ValidateMeasurement(Weight, value, Now, Now).Keys);

        [Fact]
        public void AMissingValueIsRejected() =>
            Assert.Contains("Value", MeasurementService.ValidateMeasurement(Weight, null, Now, Now).Keys);

        [Fact]
        public void AValidReadingHasNoErrors() =>
            Assert.Empty(MeasurementService.ValidateMeasurement(Weight, 72.5, Now.AddMinutes(-1), Now));
    }

    public class UnitFormatterTests
    {
        [Fact]
        public void ImperialConversions()
        {
            Assert.Equal("154.3 lb", UnitFormatter.Weight(70, UnitSystem.Imperial));
            Assert.Equal("5' 11\"", UnitFormatter.Height(180, UnitSystem.Imperial));
            Assert.Equal("3.11 mi", UnitFormatter.Distance(5, UnitSystem.Imperial));
        }
    }
}