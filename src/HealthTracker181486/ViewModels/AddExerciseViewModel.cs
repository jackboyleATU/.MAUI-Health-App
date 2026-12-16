using CommunityToolkit.Mvvm.ComponentModel;
using HealthTracker181486.Models;
using HealthTracker181486.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using CommunityToolkit.Mvvm.Input;


namespace HealthTracker181486.ViewModels
{
    public partial class AddExerciseViewModel : ObservableObject
    {
        readonly IExerciseService _exercise;

        public AddExerciseViewModel(IExerciseService exercise) => _exercise = exercise;

        public ObservableCollection<ExerciseType> Types { get; } = new();

        [RelayCommand]
        async Task LoadAsync()
        {
            if (Types.Count > 0) return;
            foreach (var type in await _exercise.GetExerciseTypesAsync())
                Types.Add(type);
        }

        [RelayCommand]
        Task StartAsync(ExerciseType type) =>
            Shell.Current.GoToAsync($"ExerciseActive?exercise={Uri.EscapeDataString(type.Name)}");

        [RelayCommand]
        Task LogPastAsync() => Shell.Current.GoToAsync("LogWorkout");
    }
}
