using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HealthTracker181486.Services
{
    public interface IExportService
    {
        Task<string> ExportCsvAsync(int days = 90);
    }

    public class ExportService : IExportService
    {
        readonly IHealthDataService _health;
        readonly IExerciseService _exercise;
        readonly IMeasurementService _measurements;

        public ExportService(IHealthDataService health, IExerciseService exercise, IMeasurementService measurements)
        {
            _health = health;
            _exercise = exercise;
            _measurements = measurements;
        }

        public async Task<string> ExportCsvAsync(int days = 90)
        {
            var inv = CultureInfo.InvariantCulture;
            var csv = new StringBuilder();

            csv.AppendLine("Daily summary");
            csv.AppendLine("Date,Steps,Distance km,Calories,Floors,Sleep minutes,Resting heart rate");
            foreach (var d in await _health.GetDailySummariesAsync(DateTime.Today.AddDays(-(days - 1)), DateTime.Today))
                csv.AppendLine(string.Join(",", d.Date.ToString("yyyy-MM-dd"), d.Steps, d.DistanceKm.ToString(inv),
                    d.CaloriesBurned, d.Floors, d.SleepMinutes, d.RestingHeartRate?.ToString() ?? ""));

            csv.AppendLine();
            csv.AppendLine("Workouts");
            csv.AppendLine("Start,Exercise,Duration minutes,Distance km,Calories");
            foreach (var w in await _exercise.GetHistoryAsync(1000))
                csv.AppendLine(string.Join(",", w.StartLocal.ToString("yyyy-MM-dd HH:mm"), Escape(w.Type.Name),
                    (w.Session.DurationSeconds / 60.0).ToString("0.#", inv), w.Session.DistanceKm?.ToString(inv) ?? "",
                    w.Session.CaloriesBurned?.ToString() ?? ""));

            csv.AppendLine();
            csv.AppendLine("Measurements");
            csv.AppendLine("Recorded,Measurement,Value,Unit");
            foreach (var m in await _measurements.GetHistoryAsync(manualOnly: true, count: 1000))
                csv.AppendLine(string.Join(",", m.RecordedLocal.ToString("yyyy-MM-dd HH:mm"), Escape(m.Type.Name),
                    m.Measurement.Value.ToString(inv), Escape(m.Type.Unit)));

            string path = Path.Combine(FileSystem.CacheDirectory, $"HealthTrack-{DateTime.Now:yyyyMMdd-HHmm}.csv");
            await File.WriteAllTextAsync(path, csv.ToString());
            return path;
        }

        static string Escape(string value) =>
            value.Contains(',') || value.Contains('"') ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
    }
}
