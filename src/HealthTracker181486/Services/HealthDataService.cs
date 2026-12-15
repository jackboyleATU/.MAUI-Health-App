using System;
using System.Collections.Generic;
using System.Text;
using HealthTracker181486.Models;
using HealthTracker181486.Data;
using Android.Health.Connect.DataTypes;

namespace HealthTracker181486.Services
{
    public class HealthDataService : IHealthDataService
    {
        public const int SlotMinutes = 30;
        public const int SlotsPerDay = 24 * 60 / SlotMinutes;

        readonly IProfileService _profile;
        readonly ActivityIntervalRepository _intervals;
        readonly SleepSessionRepository _sleep;
        readonly HealthMeasurementRepository _measurements;
        readonly IRepository<MeasurementType> _measurementTypes;

        int? _heartRateTypeId;

        public HealthDataService(IProfileService profile, ActivityIntervalRepository intervals, SleepSessionRepository sleep, HealthMeasurementRepository measurements, IRepository<MeasurementType> measurementTypes)
        {
            _profile = profile;
            _intervals = intervals;
            _sleep = sleep;
            _measurements = measurements;
            _measurementTypes = measurementTypes;
        }



        public async Task<DailySummary> GetDailySummaryAsync(DateTime date) => (await GetDailySummariesAsync(date, date))[0];

        public async Task<List<DailySummary>> GetDailySummariesAsync(DateTime firstDay, DateTime lastDay)
        {
            int userId = await _profile.GetCurrentUserIdAsync();
            var startUtc = firstDay.Date.ToUniversalTime();
            var endUtc = lastDay.Date.AddDays(1).ToUniversalTime();

            var intervals = await _intervals.GetBetweenAsync(userId, startUtc, endUtc);
            var sleeps = await _sleep.GetEndingBetweenAsync(userId, startUtc, endUtc);
            var heartRates = await _measurements.GetBetweenAsync(userId, await HeartRateTypeIdAsync(), startUtc, endUtc);

            var intervalsByDay = intervals.ToLookup(i => ToLocal(i.IntervalStart).Date);
            var sleepByDay = sleeps.ToLookup(s => ToLocal(s.EndTime).Date);
            var heartRatesByDay = heartRates.ToLookup(m => ToLocal(m.RecordedAt).Date);

            var summaries = new List<DailySummary>();
            for (var day = firstDay.Date; day <= lastDay.Date; day = day.AddDays(1))
            {
                var dayIntervals = intervalsByDay[day];
                summaries.Add(new DailySummary
                {
                    Date = day,
                    Steps = dayIntervals.Sum(i => i.Steps),
                    DistanceKm = Math.Round(dayIntervals.Sum(i => i.DistanceKm), 2),
                    CaloriesBurned = dayIntervals.Sum(i => i.CaloriesBurned),
                    Floors = dayIntervals.Sum(i => i.Floors),
                    SleepMinutes = sleepByDay[day].Sum(s => s.DurationMinutes),
                    RestingHeartRate = RestingHeartRate(heartRatesByDay[day].Select(m => m.Value)),
                });
            }

            return summaries;
        }



        public async Task<float[]> GetHalfHourSeriesAsync(DateTime date, HealthMetric metric)
        {
            if (metric is not (HealthMetric.Steps or HealthMetric.Calories))
                throw new ArgumentOutOfRangeException(nameof(metric), "Only steps and calories have a half-hour series.");

            int userId = await _profile.GetCurrentUserIdAsync();
            var dayStart = date.Date;
            var intervals = await _intervals.GetBetweenAsync(userId, dayStart.ToUniversalTime(), dayStart.AddDays(1).ToUniversalTime());

            var values = new float[SlotsPerDay];
            foreach (var interval in intervals)
            {
                int slot = SlotOf(ToLocal(interval.IntervalStart), dayStart);
                if (slot is >= 0 and < SlotsPerDay)
                    values[slot] += metric == HealthMetric.Steps ? interval.Steps : interval.CaloriesBurned;
            }
            return values;
        }

        public async Task<HeartRateDay> GetHeartRateDayAsync(DateTime date)
        {
            int userId = await _profile.GetCurrentUserIdAsync();
            var dayStart = date.Date;
            var readings = await _measurements.GetBetweenAsync(userId, await HeartRateTypeIdAsync(), dayStart.ToUniversalTime(), dayStart.AddDays(1).ToUniversalTime());

            var min = new float[SlotsPerDay];
            var max = new float[SlotsPerDay];
            foreach (var reading in readings)
            {
                int slot = SlotOf(ToLocal(reading.RecordedAt), dayStart);
                if (slot is < 0 or >= SlotsPerDay) continue;

                float bpm = (float)reading.Value;
                if (max[slot] == 0 || bpm < min[slot]) min[slot] = bpm;
                if (bpm > max[slot]) max[slot] = bpm;
            }


            var values = readings.Select(r => r.Value).ToList();
            return new HeartRateDay(
                min, max,
                Latest: values.Count > 0 ? (int)values[^1] : null,
                Lowest: values.Count > 0 ? (int)values.Min() : null,
                Highest: values.Count > 0 ? (int)values.Max() : null,
                Resting: RestingHeartRate(values));
        }

        public async Task<PeriodComparison> ComparePeriodsAsync(HealthMetric metric, int days, DateTime lastDay)
        {
            var current = await GetDailySummariesAsync(lastDay.AddDays(-(days - 1)), lastDay);
            var previous = await GetDailySummariesAsync(lastDay.AddDays(-(2 * days - 1)), lastDay.AddDays(-days));
            return new PeriodComparison(Average(current, metric), Average(previous, metric));
        }

        public async Task<List<PersonalBest>> GetPersonalBestsAsync()
        {
            var yesterday = DateTime.Today.AddDays(-1);
            var year = await GetDailySummariesAsync(yesterday.AddDays(-364), yesterday);
            var bests = new List<PersonalBest>();
            var mostSteps = year.MaxBy(s => s.Steps);
            if (mostSteps is { Steps: > 0 })
                bests.Add(new PersonalBest("Most steps in a day", mostSteps.Steps, "steps", mostSteps.Date));

            var longestSleep = year.MaxBy(s => s.SleepMinutes);
            if (longestSleep is { SleepMinutes: > 0 })
                bests.Add(new PersonalBest("Longest sleep", longestSleep.SleepMinutes, "minutes", longestSleep.Date));

            return bests;
        }

        public static double ValueOf(DailySummary summary, HealthMetric metric) => metric switch
        {
            HealthMetric.Steps => summary.Steps,
            HealthMetric.Calories => summary.CaloriesBurned,
            HealthMetric.Sleep => summary.SleepMinutes,
            HealthMetric.HeartRate => summary.RestingHeartRate ?? 0,
            _ => 0
        };


        async Task<int> HeartRateTypeIdAsync()
        {
            if (_heartRateTypeId is null)
            {
                var match = await _measurementTypes.FindAsync(t => t.Name == "Heart rate");
                _heartRateTypeId = match.FirstOrDefault()?.Id ?? throw new InvalidOperationException("The 'Heart rate' measurement type has not been seeded.");
            }
            return _heartRateTypeId.Value;
        }

        static DateTime ToLocal(DateTime storedUtc) =>
            DateTime.SpecifyKind(storedUtc, DateTimeKind.Utc).ToLocalTime();

        static int SlotOf(DateTime local, DateTime dayStart) =>
            (int)((local - dayStart).TotalMinutes / SlotMinutes);

        static int? RestingHeartRate(IEnumerable<double> readings)
        {
            var sorted = readings.OrderBy(v => v).ToList();
            if (sorted.Count < 10) return null;
            return (int)Math.Round(sorted.Take(sorted.Count / 10).Average());
        }

        static double Average(List<DailySummary> days, HealthMetric metric)
        {
            var values = days.Select(d => ValueOf(d, metric)).Where(v => metric != HealthMetric.HeartRate || v > 0).ToList();
            return values.Count == 0 ? 0 : values.Average();
        }
    }
}
