using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class ExerciseHistoryViewModel : ObservableObject
    {
        readonly IExerciseService _exercise;

        public ExerciseHistoryViewModel(IExerciseService exercise) => _exercise = exercise;

        public ObservableCollection<ExerciseHistoryItem> Items { get; } = new();

        [ObservableProperty] string weekSummary = string.Empty;

        [RelayCommand]
        async Task LoadAsync()
        {
            var history = await _exercise.GetHistoryAsync();
            Items.Clear();
            foreach (var item in history)
                Items.Add(item);

            var week = history.Where(h => h.StartLocal.Date > DateTime.Today.AddDays(-7)).ToList();
            int minutes = week.Sum(h => h.Session.DurationSeconds) / 60;
            int calories = week.Sum(h => h.Session.CaloriesBurned ?? 0);
            WeekSummary = $"{week.Count} workouts - {minutes} min - {calories:N0} kcal";
        }

        [RelayCommand]
        Task AddAsync() => Shell.Current.GoToAsync("AddExercise");

        [RelayCommand]
        Task LogPastAsync() => Shell.Current.GoToAsync("LogWorkout");
    }
}
