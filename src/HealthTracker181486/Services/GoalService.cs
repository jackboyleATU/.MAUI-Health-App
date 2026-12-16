using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using HealthTracker181486.Data;
using HealthTracker181486.Models;

namespace HealthTracker181486.Services
{
    public record GoalProgress(Goal Goal, GoalType Type, double Current)
    {
        public double Target => Goal.TargetValue;
        public double Fraction => Target <= 0 ? 0 : Math.Min(1, Current / Target);
        public bool IsMet => Current >= Target;
    }

    public interface IGoalService
    {
        Task<List<GoalType>> GetGoalTypesAsync();
        Task<List<GoalProgress>> GetProgressAsync(DateTime date);
        Task SetGoalAsync(int goalTypeId, int target, bool reminderEnabled);
    }

    public class GoalService : IGoalService
    {
        readonly IProfileService _profile;
        readonly GoalRepository _goals;
        readonly IRepository<GoalType> _goalTypes;
        readonly IHealthDataService _health;

        public GoalService(IProfileService profile, GoalRepository goals, IRepository<GoalType> goalTypes, IHealthDataService health)
        {
            _profile = profile;
            _goals = goals;
            _goalTypes = goalTypes;
            _health = health;
        }

        public Task<List<GoalType>> GetGoalTypesAsync() => _goalTypes.GetAllAsync();

        public async Task<List<GoalProgress>> GetProgressAsync(DateTime date)
        {
            int userId = await _profile.GetCurrentUserIdAsync();
            var types = (await GetGoalTypesAsync()).ToDictionary(t => t.Id);
            var goals = await _goals.GetActiveAsync(userId);
            var summary = await _health.GetDailySummaryAsync(date);

            return goals.Where(g => types.ContainsKey(g.GoalTypeId)).Select(g => new GoalProgress(g, types[g.GoalTypeId], HealthDataService.ValueOf(summary, MetricFor(types[g.GoalTypeId])))).OrderBy(p => p.Type.Id).ToList();
        }

        public async Task SetGoalAsync(int goalTypeId, int target, bool reminderEnabled)
        {
            int userId = await _profile.GetCurrentUserIdAsync();
            await _goals.SetGoalAsync(userId, goalTypeId, target, reminderEnabled);
        }

        public static HealthMetric MetricFor(GoalType type) => type.Name switch
        {
            "Steps" => HealthMetric.Steps,
            "Calories" => HealthMetric.Calories,
            "Sleep" => HealthMetric.Sleep,
            _ => throw new ArgumentException($"No metric for goal type '{type.Name}'.")
        };

        public static (int? Target, string? Error) ParseTarget(GoalType type, string? input)
        {
            bool inHours = type.Unit == "minutes";

            if (string.IsNullOrWhiteSpace(input))
                return (null, "Please enter a target");

            if (!double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double number))
                return (null, inHours ? "Enter a number of hours, e.g. 7.5" : "Target must be a whole number");

            if (!inHours && number != Math.Floor(number))
                return (null, "Target must be a whole number");

            int stored = (int)Math.Round(inHours ? number * 60 : number);
            if (stored < type.MinTarget || stored > type.MaxTarget)
                return (null, $"Target must be between {FormatTarget(type, type.MinTarget)} and {FormatTarget(type, type.MaxTarget)}");

            return (stored, null);
        }

        public static string FormatTarget(GoalType type, double value) =>
            type.Unit == "minutes" ? $"{value / 60:0.#} hours" : $"{value:N0} {type.Unit}";
    }
}
