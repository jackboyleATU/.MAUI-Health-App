using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Models;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class ProfileViewModel : ObservableObject
    {
        readonly IProfileService _profile;
        readonly IExerciseService _exercise;

        public ProfileViewModel(IProfileService profile, IExerciseService exercise)
        {
            _profile = profile;
            _exercise = exercise;
        }

        [ObservableProperty] string name = string.Empty;
        [ObservableProperty] string email = string.Empty;
        [ObservableProperty] string dateOfBirthText = string.Empty;
        [ObservableProperty] string sexText = string.Empty;
        [ObservableProperty] string heightText = string.Empty;
        [ObservableProperty] string weightText = string.Empty;
        [ObservableProperty] string bmiText = "–";
        [ObservableProperty] string ageText = "–";
        [ObservableProperty] string workoutCountText = "0";

        [RelayCommand]
        async Task LoadAsync()
        {
            var user = await _profile.GetCurrentUserAsync();
            if (user is null) return;

            Name = user.Name;
            Email = user.Email;
            DateOfBirthText = user.DateOfBirth.ToString("d MMM yyyy");
            SexText = user.Sex == Sex.PreferNotToSay ? "Prefer not to say" : user.Sex.ToString();
            HeightText = $"{user.HeightCm:0.#} cm";
            WeightText = $"{user.WeightKg:0.#} kg";

            double metres = user.HeightCm / 100;
            BmiText = (user.WeightKg / (metres * metres)).ToString("0.0");

            int age = DateTime.Today.Year - user.DateOfBirth.Year;
            if (user.DateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;
            AgeText = age.ToString();

            WorkoutCountText = (await _exercise.GetHistoryAsync(int.MaxValue)).Count.ToString();
        }

        [RelayCommand]
        Task EditAsync() => Shell.Current.GoToAsync("EditProfile");
    }
}
