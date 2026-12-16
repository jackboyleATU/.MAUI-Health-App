using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Services;
using Xamarin.Google.Crypto.Tink.Proto;

namespace HealthTracker181486.ViewModels
{
    public record GoalCard(GoalProgress Progress, string Icon, Color Color)
    {
        public string Name => Progress.Type.Name == "Calories" ? "Calories burned" : Progress.Type.Name;

        public string ProgressText => Progress.Type.Unit == "minutes" ? $"{Hm(Progress.Current)} / {Hm(Progress.Target)}" : $"{Progress.Current:N0} / {Progress.Target:N0}";

        public string Description => $"{Name}: {ProgressText}. " + (Progress.IsMet ? "Goal met." : $"{Progress.Fraction:P0} complete.") + " Tap to change this goal.";

        static string Hm(double minutes) => $"{(int)minutes / 60}h {(int)minutes % 60:00}m";
    }

    public partial class GoalsViewModel : ObservableObject
    {
        readonly IGoalService _goals;

        public GoalsViewModel(IGoalService goals) => _goals = goals;

        public ObservableCollection<GoalCard> Cards { get; } = new();

        [ObservableProperty] string summaryText = string.Empty;
        [ObservableProperty] string percentText = "0%";
        [ObservableProperty] DoubleCollection summaryRing = DashboardViewModel.RingDash(0, 80);


        [RelayCommand]
        async Task LoadAsync()
        {
            var progress = await _goals.GetProgressAsync(DateTime.Today);

            Cards.Clear();
            foreach (var p in progress)
                Cards.Add(new GoalCard(p, IconFor(p.Type.Name), ColorFor(p.Type.Name)));

            int met = progress.Count(p => p.IsMet);
            double fraction = progress.Count == 0 ? 0 : (double)met / progress.Count;
            SummaryText = $"{met} of {progress.Count} goals met";
            PercentText = fraction.ToString("P0");
            SummaryRing = DashboardViewModel.RingDash(fraction, 80);
        }

        [RelayCommand]
        Task EditAsync(GoalCard card) => Shell.Current.GoToAsync($"SetGoal?goal={card.Progress.Type.Name}");

        static string IconFor(string name) => name switch
        {
            "Steps" => "walking.png",
            "Calories" => "fire.png",
            _ => "moon.png"
        };

        static Color ColorFor(string name) =>
            Application.Current!.Resources.TryGetValue($"{name}Color", out var value) && value is Color color ? color : Colors.LimeGreen;
    }
}
