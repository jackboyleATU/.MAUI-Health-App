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
        readonly ISettingsService _settings;

        public ProfileViewModel(IProfileService profile, IExerciseService exercise, ISettingsService settings)
        {
            _profile = profile;
            _exercise = exercise;
            _settings = settings;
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
            HeightText = UnitFormatter.Height(user.HeightCm, _settings.Units);
            WeightText = UnitFormatter.Weight(user.WeightKg, _settings.Units);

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
