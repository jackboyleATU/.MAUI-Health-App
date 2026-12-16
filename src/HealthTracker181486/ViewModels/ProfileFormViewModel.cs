using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Models;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class ProfileFormViewModel : ObservableObject
    {
        readonly IProfileService _profile;
        User? _existing;

        public ProfileFormViewModel(IProfileService profile)
        {
            _profile = profile;
        }

        public List<string> SexOptions { get; } = new() { "Male", "Female", "Prefer not to say" };
        public DateTime MaximumDateOfBirth => DateTime.Today;

        [ObservableProperty] bool isCreating;
        [ObservableProperty] bool isBusy;
        [ObservableProperty] string title = "Edit profile";
        [ObservableProperty] string saveButtonText = "Save changes";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DisplayName))]
        string name = string.Empty;

        [ObservableProperty] string email = string.Empty;
        [ObservableProperty] DateTime dateOfBirth = new(2000, 1, 1);
        [ObservableProperty] int sexIndex = -1;
        [ObservableProperty] string heightText = string.Empty;
        [ObservableProperty] string weightText = string.Empty;

        [ObservableProperty] string? nameError;
        [ObservableProperty] string? emailError;
        [ObservableProperty] string? dateOfBirthError;
        [ObservableProperty] string? sexError;
        [ObservableProperty] string? heightError;
        [ObservableProperty] string? weightError;


        public string DisplayName => string.IsNullOrWhiteSpace(Name) ? "Your name" : Name.Trim();

        [RelayCommand]
        async Task LoadAsync()
        {
            _existing = await _profile.GetCurrentUserAsync();
            IsCreating = _existing is null;
            Title = IsCreating ? "Create your profile" : "Edit profile";
            SaveButtonText = IsCreating ? "Create profile" : "Save changes";

            if (_existing is null) return;

            Name = _existing.Name;
            Email = _existing.Email;
            DateOfBirth = _existing.DateOfBirth;
            SexIndex = (int)_existing.Sex - 1;
            HeightText = _existing.HeightCm.ToString("0.#");
            WeightText = _existing.WeightKg.ToString("0.#");
        }

        [RelayCommand]
        async Task SaveAsync()
        {
            double? height = double.TryParse(HeightText, out var h) ? h : null;
            double? weight = double.TryParse(WeightText, out var w) ? w : null;
            var sex = SexIndex >= 0 ? (Sex)(SexIndex + 1) : Sex.NotSpecified;

            var errors = ProfileValidator.Validate(Name, Email, DateOfBirth, sex, height, weight, DateTime.Today);
            NameError = errors.GetValueOrDefault("Name");
            EmailError = errors.GetValueOrDefault("Email");
            DateOfBirthError = errors.GetValueOrDefault("DateOfBirth");
            SexError = errors.GetValueOrDefault("Sex");
            HeightError = errors.GetValueOrDefault("Height");
            WeightError = errors.GetValueOrDefault("Weight");
            if (errors.Count > 0) return;

            var user = _existing ?? new User();
            user.Name = Name.Trim();
            user.Email = Email.Trim();
            user.DateOfBirth = DateOfBirth.Date;
            user.Sex = sex;
            user.HeightCm = height!.Value;
            user.WeightKg = weight!.Value;

            IsBusy = true;
            try
            {
                if (IsCreating)
                {
                    await _profile.CreateProfileAsync(user);
                    await Shell.Current.DisplayAlertAsync("Welcome to HealthTrack",
                        "Your profile is ready. 90 days of simulated wearable data have been added so you can explore the app.", "OK");
                }
                else
                {
                    await _profile.UpdateProfileAsync(user);
                    await Shell.Current.DisplayAlertAsync("Profile saved", "Your details have been updated.", "OK");
                }
                await Shell.Current.GoToAsync("..");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        async Task CancelAsync()
        {
            if (IsCreating) return;

            bool discard = await Shell.Current.DisplayAlertAsync("Discard changes?", "Any changes you made will be lost", "Discard", "Keep editing");
            if (discard)
                await Shell.Current.GoToAsync("..");
        }

    }
}
