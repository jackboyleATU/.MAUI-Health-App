using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class MetricDetailViewModel : ObservableObject, IQueryAttributable
    {
        readonly IHealthDataService _health;
        readonly IGoalService _goals;

        public MetricDetailViewModel(IHealthDataService health, IGoalService goals)
        {
            _health = health;
            _goals = goals;
        }

        [ObservableProperty] HealthMetric metric = HealthMetric.Steps;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(NextDayCommand))]
        DateTime selectedDate = DateTime.Today;

        [ObservableProperty] string title = string.Empty;
        [ObservableProperty] string dayText = "Today";
        [ObservableProperty] string valueText = string.Empty;
        [ObservableProperty] string unitText = string.Empty;
        [ObservableProperty] string secondaryText = string.Empty;
        [ObservableProperty] string goalText = string.Empty;
        [ObservableProperty] double progress;
        [ObservableProperty] bool hasGoal;
        [ObservableProperty] bool showDayChart;
        [ObservableProperty] bool showHeartRateChart;
        [ObservableProperty] Color accentColor = Colors.LimeGreen;

        [ObservableProperty] string dayChartTitle = string.Empty;
        [ObservableProperty] string weekChartTitle = string.Empty;
        [ObservableProperty] string headlineDescription = string.Empty;
        [ObservableProperty] string dayChartDescription = string.Empty;
        [ObservableProperty] string weekChartDescription = string.Empty;

        [ObservableProperty] float[] daySeries = new float[48];
        [ObservableProperty] float[] heartMin = new float[48];
        [ObservableProperty] float[] heartMax = new float[48];
        [ObservableProperty] float[] weekSeries = new float[7];
        [ObservableProperty] string[] weekLabels = new string[7];

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("metric", out var value) && Enum.TryParse(value?.ToString(), out HealthMetric parsed)) Metric = parsed;
        }

        bool CanGoForward() => SelectedDate < DateTime.Today;

        [RelayCommand]
        async Task PreviousDayAsync()
        {
            SelectedDate = SelectedDate.AddDays(-1);
            await LoadAsync();
        }

        [RelayCommand(CanExecute = nameof(CanGoForward))]
        async Task NextDayAsync()
        {
            SelectedDate = SelectedDate.AddDays(1);
            await LoadAsync();
        }

        [RelayCommand]
        Task SetGoalAsync() => Shell.Current.GoToAsync($"SetGoal?goal={Metric}");

        [RelayCommand]
        async Task LoadAsync()
        {
            var date = SelectedDate;
            DayText = date == DateTime.Today ? "Today"
                : date == DateTime.Today.AddDays(-1) ? "Yesterday"
                : date.ToString("ddd d MMM");

            Title = Metric == HealthMetric.HeartRate ? "Heart rate" : Metric.ToString();
            AccentColor = Application.Current!.Resources.TryGetValue($"{Metric}Color", out var found) && found is Color color ? color : Colors.LimeGreen;
            HasGoal = Metric != HealthMetric.HeartRate;
            ShowDayChart = Metric is HealthMetric.Steps or HealthMetric.Calories;
            ShowHeartRateChart = Metric == HealthMetric.HeartRate;

            var summary = await _health.GetDailySummaryAsync(date);
            var goal = (await _goals.GetProgressAsync(date)).FirstOrDefault(p => GoalService.MetricFor(p.Type) == Metric);
            Progress = goal?.Fraction ?? 0;
            GoalText = goal is null ? string.Empty : goal.IsMet ? $"Goal of {GoalService.FormatTarget(goal.Type, goal.Target)} reached"
                : $"{goal.Fraction:P0} of your {GoalService.FormatTarget(goal.Type, goal.Target)} goal";

            switch (Metric)
            {
                case HealthMetric.Steps:
                    ValueText = summary.Steps.ToString("N0");
                    UnitText = "steps";
                    SecondaryText = $"{summary.DistanceKm:0.00} km\n{summary.Floors} floors";
                    DayChartTitle = "Steps by time of day";
                    break;
                case HealthMetric.Calories:
                    ValueText = summary.CaloriesBurned.ToString("N0");
                    UnitText = "kcal burned";
                    SecondaryText = string.Empty;
                    DayChartTitle = "Calories by time of day";
                    break;
                case HealthMetric.Sleep:
                    ValueText = $"{summary.SleepMinutes / 60} h {summary.SleepMinutes % 60} min";
                    UnitText = "sleep last night";
                    SecondaryText = string.Empty;
                    break;
                case HealthMetric.HeartRate:
                    var heart = await _health.GetHeartRateDayAsync(date);
                    ValueText = heart.Lowest is null ? "No readings" : $"{heart.Lowest}–{heart.Highest}";
                    UnitText = "bpm range";
                    SecondaryText = heart.Resting is int resting ? $"Resting {resting} bpm" : string.Empty;
                    HeartMin = heart.Min;
                    HeartMax = heart.Max;
                    break;
            }
            HeadlineDescription = $"{Title}, {DayText}: {ValueText} {UnitText}. {GoalText}";

            if (ShowDayChart)
            {
                DaySeries = await _health.GetHalfHourSeriesAsync(date, Metric);
                float peak = DaySeries.Max();
                int peakSlot = Array.IndexOf(DaySeries, peak);
                DayChartDescription = peak > 0 ? $"{DayChartTitle}. Busiest half hour starts at {TimeSpan.FromMinutes(peakSlot * 30).ToString(@"hh\:mm")}." : "No activity recorded for this day.";
            }

            var week = await _health.GetDailySummariesAsync(date.AddDays(-6), date);
            WeekSeries = week.Select(d => (float)(Metric == HealthMetric.Sleep ? d.SleepMinutes / 60.0 : HealthDataService.ValueOf(d, Metric))).ToArray();
            WeekLabels = week.Select(d => d.Date.Day.ToString()).ToArray();
            WeekChartTitle = Metric switch
            {
                HealthMetric.Steps => "Steps over 7 days",
                HealthMetric.Calories => "Calories over 7 days",
                HealthMetric.Sleep => "Hours of sleep over 7 days",
                _ => "Resting heart rate over 7 days"
            };
            var best = week.MaxBy(d => HealthDataService.ValueOf(d, Metric));
            WeekChartDescription = best is null ? WeekChartTitle : $"{WeekChartTitle}. Highest on {best.Date:dddd d MMMM}.";
        }
    }

}
