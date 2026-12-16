using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        const double RingDiameter = 90;
        const double RingThickness = 8;

        readonly IProfileService _profile;
        readonly IHealthDataService _health;
        readonly IGoalService _goals;

        public DashboardViewModel(IProfileService profile, IHealthDataService health, IGoalService goals)
        {
            _profile = profile;
            _health = health;
            _goals = goals;
        }

        [ObservableProperty] string initial = "?";

        [ObservableProperty] string stepsText = "0";
        [ObservableProperty] string stepsGoalText = string.Empty;
        [ObservableProperty] DoubleCollection stepsRing = RingDash(0);
        [ObservableProperty] string stepsDescription = string.Empty;

        [ObservableProperty] string caloriesText = "0";
        [ObservableProperty] string caloriesGoalText = string.Empty;
        [ObservableProperty] DoubleCollection caloriesRing = RingDash(0);
        [ObservableProperty] string caloriesDescription = string.Empty;

        [ObservableProperty] string heartRateText = "–";
        [ObservableProperty] string heartRateDescription = string.Empty;

        [ObservableProperty] string sleepHoursText = "0";
        [ObservableProperty] string sleepMinutesText = "0";
        [ObservableProperty] string sleepDescription = string.Empty;

        [RelayCommand]
        async Task LoadAsync()
        {
            var user = await _profile.GetCurrentUserAsync();
            if (user is null)
            {
                await Shell.Current.GoToAsync("CreateProfile");
                return;
            }
            Initial = user.Name.Trim()[..1].ToUpperInvariant();

            var today = DateTime.Today;
            var summary = await _health.GetDailySummaryAsync(today);
            var progress = await _goals.GetProgressAsync(today);
            var heart = await _health.GetHeartRateDayAsync(today);

            var stepsGoal = progress.FirstOrDefault(p => p.Type.Name == "Steps");
            StepsText = summary.Steps.ToString("N0");
            StepsGoalText = stepsGoal is null ? string.Empty : $"of {stepsGoal.Target:N0}";
            StepsRing = RingDash(stepsGoal?.Fraction ?? 0);
            StepsDescription = $"Steps today: {StepsText} {StepsGoalText}";

            var caloriesGoal = progress.FirstOrDefault(p => p.Type.Name == "Calories");
            CaloriesText = summary.CaloriesBurned.ToString("N0");
            CaloriesGoalText = caloriesGoal is null ? string.Empty : $"of {caloriesGoal.Target:N0}";
            CaloriesRing = RingDash(caloriesGoal?.Fraction ?? 0);
            CaloriesDescription = $"Calories burned today: {CaloriesText} {CaloriesGoalText}";

            HeartRateText = heart.Latest?.ToString() ?? "-";
            HeartRateDescription = heart.Latest is int bpm ? $"Latest heart rate {bpm} beats per minute" : "No heart rate readings today";

            SleepHoursText = (summary.SleepMinutes / 60).ToString();
            SleepMinutesText = (summary.SleepMinutes % 60).ToString();
            SleepDescription = $"Last night's sleep: {SleepHoursText} hours {SleepMinutesText} minutes";
        }

        public static DoubleCollection RingDash(double fraction, double diameter = RingDiameter, double thickness = RingThickness)
        {
            double circumference = Math.PI * (diameter - thickness) / thickness;
            double dash = Math.Max(0.01, fraction * circumference - 1);
            return new DoubleCollection { dash, circumference + 10 };
        }

        [RelayCommand]
        Task OpenAsync(string route) => Shell.Current.GoToAsync(route);

        [RelayCommand]
        Task StartExerciseAsync(string exercise) => Shell.Current.GoToAsync($"ExerciseActive?exercise={Uri.EscapeDataString(exercise)}");

        [RelayCommand]
        async Task ShowMenuAsync()
        {
            string choice = await Shell.Current.DisplayActionSheetAsync("Menu", "Cancel", null, "Measurements", "Settings", "About");
            if (choice is "Measurements" or "Settings" or "About")
                await Shell.Current.GoToAsync(choice);
        }
    }
}
