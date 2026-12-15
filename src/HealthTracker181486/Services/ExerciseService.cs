using System;
using System.Collections.Generic;
using System.Text;
using HealthTracker181486.Data;
using HealthTracker181486.Models;

namespace HealthTracker181486.Services
{
    public record ExerciseHistoryItem(ExerciseSession Session, ExerciseType Type)
    {
        public DateTime StartLocal => DateTime.SpecifyKind(Session.StartTime, DateTimeKind.Utc).ToLocalTime();
        public string DateText => StartLocal.ToString("ddd d MMM, HH:mm");
        public string DurationText => TimeSpan.FromSeconds(Session.DurationSeconds).ToString(@"h\:mm\:ss");
        public string DetailText => Session.DistanceKm is double km
            ? $"{km:0.##} km - {Session.CaloriesBurned ?? 0} kcal"
            : $"{Session.CaloriesBurned ?? 0} kcal";
    }

    public interface IExerciseService
    {
        Task<List<ExerciseType>> GetExerciseTypesAsync();
        Task<ExerciseType?> GetExerciseTypeAsync(string name);
        Task<List<ExerciseHistoryItem>> GetHistoryAsync(int count = 50);

        Task<ExerciseSession> LogSessionAsync(int exerciseTypeId, DateTime startLocal, TimeSpan duration, double? distanceKm);
    }

    public class ExerciseService : IExerciseService
    {
        readonly IProfileService _profile;
        readonly ExerciseSessionRepository _sessions;
        readonly IRepository<ExerciseType> _types;
        readonly ActivityIntervalRepository _intervals;

        public ExerciseService(IProfileService profile, ExerciseSessionRepository sessions, IRepository<ExerciseType> types, ActivityIntervalRepository intervals)
        {
            _profile = profile;
            _sessions = sessions;
            _types = types;
            _intervals = intervals;
        }

        public Task<List<ExerciseType>> GetExerciseTypesAsync() =>
            _types.GetAllAsync();

        public async Task<ExerciseType?> GetExerciseTypeAsync(string name) =>
            (await _types.FindAsync(t => t.Name == name)).FirstOrDefault();

        public async Task<List<ExerciseHistoryItem>> GetHistoryAsync(int count = 50)
        {
            int userId = await _profile.GetCurrentUserIdAsync();
            var types = (await _types.GetAllAsync()).ToDictionary(t => t.Id);
            var sessions = await _sessions.GetRecentAsync(userId, count);

            return sessions.Where(s => types.ContainsKey(s.ExerciseTypeId)).Select(s => new ExerciseHistoryItem(s, types[s.ExerciseTypeId])).ToList();
        } 

        public async Task<ExerciseSession> LogSessionAsync(int exerciseTypeId, DateTime startLocal, TimeSpan duration, double? distanceKm)
        {
            var user = await _profile.GetCurrentUserAsync() ?? throw new InvalidOperationException("No profile has been created yet.");
            var type = await _types.GetByIdAsync(exerciseTypeId) ?? throw new InvalidOperationException($"Exercise type {exerciseTypeId} does not exist");

            var session = new ExerciseSession
            {
                UserId = user.Id,
                ExerciseTypeId = type.Id,
                StartTime = startLocal.ToUniversalTime(),
                DurationSeconds = (int)duration.TotalSeconds,
                DistanceKm = type.TracksDistance ? distanceKm : null,
                CaloriesBurned = EstimateCalories(type.MetValue, user.WeightKg, duration),
                Source = DataSource.Manual
            };
            await _sessions.InsertAsync(session);
            await AddToActivityAsync(user.Id, startLocal, duration, session.CaloriesBurned ?? 0, session.DistanceKm ?? 0);
            return session;
        }

        public static int EstimateCalories(double met, double weightKg, TimeSpan duration) =>
            (int)Math.Round(met * weightKg * duration.TotalHours);

        public static Dictionary<string, string> ValidateSession(ExerciseType? type, DateTime startLocal, TimeSpan duration, double? distanceKm, DateTime now)
        {
            var errors = new Dictionary<string, string>();

            if (type is null)
                errors["Type"] = "Please choose an exercise";
            if (startLocal > now)
                errors["Start"] = "The start time can't be in the future";
            if (duration < TimeSpan.FromMinutes(1))
                errors["Duration"] = "Duration must be at least 1 minute";
            else if (duration > TimeSpan.FromHours(12))
                errors["Duration"] = "Duration must be 12 hours or less";
            if (type is { TracksDistance: true } && distanceKm is < 0 or > 300)
                errors["Distance"] = "Enter 0–300 km";

            return errors;
        }

        async Task AddToActivityAsync(int userId, DateTime, DateTime startLocal, TimeSpan duration, int calories, double distanceKm)
        {
            var end = startLocal + duration;
            var slot = startLocal.Date.AddMinutes(Math.Floor(startLocal.TimeOfDay.TotalMinutes / 30) * 30);
            
            for (; slot < end; slot = slot.AddMinutes(30))
            {
                var overlapStart = slot > startLocal ? slot : startLocal;
                var overlapEnd = slot.AddMinutes(30) < end ? slot.AddMinutes(30) : end;
                double share = (overlapEnd - overlapStart).TotalMinutes / duration.TotalMinutes;
                if (share <= 0) continue;

                await _intervals.InsertAsync(new ActivityInterval
                {
                    UserId = userId,
                    IntervalStart = slot.ToUniversalTime(),
                    CaloriesBurned = (int)Math.Round(calories * share),
                    DistanceKm = Math.Round(distanceKm * share, 3)
                });
            }
        }
    }
}
