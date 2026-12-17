using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Models;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public enum TrendRange { Week, Month, Year }

    public partial class Segment : ObservableObject
    {
        public Segment(string name, object value) { Name = name; Value = value; }

        public string Name { get; }
        public object Value { get; }
        [ObservableProperty] bool isSelected;
    }

    public record TrendStat(HealthMetric Metric, string Name, string ValueText, string ChangeText, Color ChangeColor, string Description); 
    public record BestItem(string Icon, string Title, string DateText, string ValueText);

    public partial class TrendsViewModel : ObservableObject
    {
        static readonly Color Good = Color.FromArgb("#44D211");
        static readonly Color Bad = Color.FromArgb("#FF5C5C");
        static readonly HealthMetric[] AllMetrics = { HealthMetric.Steps, HealthMetric.Calories, HealthMetric.Sleep, HealthMetric.HeartRate };

        readonly IHealthDataService _health;
        readonly IExerciseService _exercise;
        List<DailySummary> _current = new(), _previous = new();
        TrendRange _range = TrendRange.Week;
        HealthMetric _metric = HealthMetric.Steps;

        public TrendsViewModel(IHealthDataService health, IExerciseService exercise)
        {
            _health = health;
            _exercise = exercise;

            foreach (var range in Enum.GetValues<TrendRange>())
                Ranges.Add(new Segment(range.ToString(), range) { IsSelected = range == _range });
            foreach (var metric in AllMetrics)
                Metrics.Add(new Segment(NameOf(metric), metric) { IsSelected = metric == _metric });
        }

        public ObservableCollection<Segment> Ranges { get; } = new();
        public ObservableCollection<Segment> Metrics { get; } = new();
        public ObservableCollection<TrendStat> Stats { get; } = new();
        public ObservableCollection<BestItem> Bests { get; } = new();

        [ObservableProperty] string periodText = string.Empty;
        [ObservableProperty] string insightTitle = string.Empty;
        [ObservableProperty] string insightText = string.Empty;
        [ObservableProperty] string insightArrow = "▲";
        [ObservableProperty] Color insightColor = Good;

        [ObservableProperty] string chartTitle = string.Empty;
        [ObservableProperty] float[] chartValues = Array.Empty<float>();
        [ObservableProperty] string[] chartLabels = Array.Empty<string>();
        [ObservableProperty] Color chartColor = Good;
        [ObservableProperty] string chartDescription = string.Empty;

        int Days => _range switch { TrendRange.Week => 7, TrendRange.Month => 30, _ => 365 };
        string PeriodName => _range.ToString().ToLower();

        [RelayCommand]
        async Task SelectRangeAsync(Segment segment)
        {
            Select(Ranges, segment);
            _range = (TrendRange)segment.Value;
            await LoadAsync();
        }

        [RelayCommand]
        void SelectMetric(Segment segment)
        {
            Select(Metrics, segment);
            _metric = (HealthMetric)segment.Value;
            UpdateChart();
        }

        /// <summary>Opens the detail page for the tapped average, as the CA1 feedback suggested.</summary>
        [RelayCommand]
        Task OpenMetricAsync(TrendStat stat) =>
            Shell.Current.GoToAsync($"MetricDetail?metric={stat.Metric}");

        [RelayCommand]
        async Task LoadAsync()
        {
            var all = await _health.GetDailySummariesAsync(DateTime.Today.AddDays(-(2 * Days - 1)), DateTime.Today);
            _previous = all.Take(Days).ToList();
            _current = all.Skip(Days).ToList();
            PeriodText = $"This {PeriodName} vs last {PeriodName}";

            Stats.Clear();
            var changes = new List<(HealthMetric Metric, double Change)>();
            foreach (var metric in AllMetrics)
            {
                double now = HealthDataService.Average(_current, metric);
                double before = HealthDataService.Average(_previous, metric);
                double? change = new PeriodComparison(now, before).PercentChange;
                if (change is double c) changes.Add((metric, c));

                bool good = change is null || (metric == HealthMetric.HeartRate ? change <= 0 : change >= 0);
                string changeText = change is double pct ? $"{(pct >= 0 ? "▲" : "▼")} {Math.Abs(pct):0}%" : "-";
                Stats.Add(new TrendStat(metric, NameOf(metric), Format(metric, now) + PerDay(metric), changeText, good ? Good : Bad, $"{NameOf(metric)}: average {Format(metric, now)}, {(change is double p ? $"{(p >= 0 ? "up" : "down")} {Math.Abs(p):0} percent" : "no previous data")}"));
            }

            BuildInsight(changes);
            UpdateChart();
            if (Bests.Count == 0) await LoadBestsAsync();
        }

        void BuildInsight(List<(HealthMetric Metric, double Change)> changes)
        {
            if (changes.Count == 0)
            {
                InsightTitle = "Not enough data yet";
                InsightText = $"Keep tracking and a comparison with last {PeriodName} will appear here.";
                return;
            }

            var (metric, change) = changes.MaxBy(c => Math.Abs(c.Change));
            bool up = change >= 0;
            bool good = metric == HealthMetric.HeartRate ? !up : up;

            InsightArrow = up ? "▲" : "▼";
            InsightColor = good ? Good : Bad;
            InsightTitle = $"{NameOf(metric)} {(up ? "up" : "down")} {Math.Abs(change):0}%";
            InsightText = $"You averaged {Format(metric, HealthDataService.Average(_current, metric))}{PerDay(metric)} this {PeriodName}, " +
              $"compared with {Format(metric, HealthDataService.Average(_previous, metric))} last {PeriodName}." +
              (good ? " Nice work!" : string.Empty);
        }

        void UpdateChart()
        {
            ChartTitle = _metric == HealthMetric.Sleep ? "Sleep (hours)" : NameOf(_metric);
            ChartColor = Application.Current!.Resources.TryGetValue($"{_metric}Color", out var c) && c is Color color ? color : Good;

            if (_range == TrendRange.Year)
            {
                var months = _current.GroupBy(d => new DateTime(d.Date.Year, d.Date.Month, 1)).OrderBy(g => g.Key).ToList();
                ChartValues = months.Select(m => ChartValue(HealthDataService.Average(m, _metric))).ToArray();
                ChartLabels = months.Select(m => m.Key.ToString("MMM")[..1]).ToArray();
            }
            else
            {
                ChartValues = _current.Select(d => ChartValue(HealthDataService.ValueOf(d, _metric))).ToArray();
                ChartLabels = _current.Select(d => _range == TrendRange.Week ? d.Date.ToString("ddd")[..2] : d.Date.Day.ToString()).ToArray();
            }

            double avg = HealthDataService.Average(_current, _metric);
            ChartDescription = $"Line chart of {NameOf(_metric).ToLower()} this {PeriodName}. Average {Format(_metric, avg)}.";
        }

        async Task LoadBestsAsync()
        {
            foreach (var best in await _health.GetPersonalBestsAsync())
            {
                bool sleep = best.Unit == "minutes";
                Bests.Add(new BestItem(sleep ? "moon.png" : "walking.png", best.Title, best.Date.ToString("d MMM yyyy"), sleep ? Format(HealthMetric.Sleep, best.Value) : $"{best.Value:N0}"));
            }

            var longest = (await _exercise.GetHistoryAsync(500)).Where(h => h.Session.DistanceKm is > 0).MaxBy(h => h.Session.DistanceKm);
            if (longest is not null)
                Bests.Add(new BestItem(longest.Type.IconValue, $"Longest {longest.Type.Name.ToLower()}", longest.StartLocal.ToString("d MMM yyyy"), $"{longest.Session.DistanceKm:0.0} km"));
        }

        float ChartValue(double v) => (float)(_metric == HealthMetric.Sleep ? v / 60 : v);

        static string NameOf(HealthMetric m) => m switch
        {
            HealthMetric.HeartRate => "Resting HR",
            HealthMetric.Calories => "Calories",
            _ => m.ToString()
        };

        static string Format(HealthMetric m, double v) => m switch
        {
            HealthMetric.Sleep => $"{(int)v / 60}h {(int)v % 60:00}m",
            HealthMetric.HeartRate => v > 0 ? $"{v:0} bpm" : "-",
            HealthMetric.Calories => $"{v:N0} kcal",
            _ => $"{v:N0}"
        };

        static string PerDay(HealthMetric m) => m is HealthMetric.Steps or HealthMetric.Calories ? "/day" : string.Empty;

        static void Select(IEnumerable<Segment> segments, Segment chosen)
        {
            foreach (var s in segments) s.IsSelected = s == chosen;
        }
    }
}
