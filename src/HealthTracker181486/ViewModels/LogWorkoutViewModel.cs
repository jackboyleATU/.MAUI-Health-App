using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Models;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class LogWorkoutViewModel : ObservableObject
    {
        readonly IExerciseService _exercise;
        readonly IProfileService _profile;
        double _weightKg;

        public LogWorkoutViewModel(IExerciseService exercise, IProfileService profile)
        {
            _exercise = exercise;
            _profile = profile;
        }

        public ObservableCollection<ExerciseType> Types { get; } = new();
        public DateTime Today => DateTime.Today;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowDistance), nameof(EstimateText))]
        ExerciseType? selectedType;

        [ObservableProperty] DateTime? date = DateTime.Today;
        [ObservableProperty] TimeSpan? time = DateTime.Now.TimeOfDay.Subtract(TimeSpan.FromHours(1));

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(EstimateText))]
        string? durationText = "30";

        [ObservableProperty] string? distanceText;

        [ObservableProperty] string? typeError;
        [ObservableProperty] string? startError;
        [ObservableProperty] string? durationError;
        [ObservableProperty] string? distanceError;
        [ObservableProperty] bool isBusy;

        public bool ShowDistance => SelectedType?.TracksDistance == true;

        public string EstimateText =>
            SelectedType is not null && TryParse(DurationText) is double minutes && minutes > 0
                ? $"About {ExerciseService.EstimateCalories(SelectedType.MetValue, _weightKg, TimeSpan.FromMinutes(minutes))} kcal"
                : string.Empty;

        [RelayCommand]
        async Task LoadAsync()
        {
            if (Types.Count > 0) return;
            _weightKg = (await _profile.GetCurrentUserAsync())?.WeightKg ?? 0;
            foreach (var type in await _exercise.GetExerciseTypesAsync())
                Types.Add(type);
        }

        [RelayCommand]
        async Task SaveAsync()
        {
            var start = (Date ?? DateTime.Today) + (Time ?? TimeSpan.Zero);
            double? minutes = TryParse(DurationText);
            double? distance = ShowDistance ? TryParse(DistanceText) : null;
            var duration = TimeSpan.FromMinutes(minutes ?? 0);

            var errors = ExerciseService.ValidateSession(SelectedType, start, duration, distance, DateTime.Now);
            if (minutes is null) errors["Duration"] = "Enter the duration in minutes";

            TypeError = errors.GetValueOrDefault("Type");
            StartError = errors.GetValueOrDefault("Start");
            DurationError = errors.GetValueOrDefault("Duration");
            DistanceError = errors.GetValueOrDefault("Distance");
            if (errors.Count > 0) return;

            IsBusy = true;
            try
            {
                await _exercise.LogSessionAsync(SelectedType!.Id, start, duration, distance);
                await Shell.Current.GoToAsync("//MainPage/ExerciseList");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        Task CancelAsync() => Shell.Current.GoToAsync("..");

        static double? TryParse(string? text) =>
            double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double value) ? value : null;
    }
}
