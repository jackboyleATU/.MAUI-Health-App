using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        readonly ISettingsService _settings;
        readonly IExportService _export;
        readonly IProfileService _profile;

        public SettingsViewModel(ISettingsService settings, IExportService export, IProfileService profile)
        {
            _settings = settings;
            _export = export;
            _profile = profile;

            UnitIndex = (int)settings.Units;
            ThemeIndex = (int)settings.Theme;
            GoalAlertsEnabled = settings.GoalAlertsEnabled;
        }

        public IReadOnlyList<string> UnitOptions { get; } = new[] { "Metric (kg, cm, km)", "Imperial (lb, ft, mi)" };
        public IReadOnlyList<string> ThemeOptions { get; } = new[] { "System", "Light", "Dark" };

        [ObservableProperty] int unitIndex;
        [ObservableProperty] int themeIndex;
        [ObservableProperty] bool goalAlertsEnabled;
        [ObservableProperty] bool isBusy;

        partial void OnUnitIndexChanged(int value) => _settings.Units = (UnitSystem)value;
        partial void OnGoalAlertsEnabledChanged(bool value) => _settings.GoalAlertsEnabled = value;
        partial void OnThemeIndexChanged(int value)
        {
            _settings.Theme = (ThemePreference)value;
            App.ApplyTheme((ThemePreference)value);
        }

        [RelayCommand]
        async Task ExportAsync()
        {
            IsBusy = true;
            try
            {
                string path = await _export.ExportCsvAsync();
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "HealthTrack data",
                    File = new ShareFile(path, "text/csv")
                });
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        async Task DeleteAllAsync()
        {
            bool confirm = await Shell.Current.DisplayAlertAsync("Delete all data?", "Your profile, goals, workouts and readings will be permanently deleted.", "Delete", "Cancel");
            if (!confirm) return;

            await _profile.DeleteAllDataAsync();
            Preferences.Default.Clear();
            App.ApplyTheme(_settings.Theme);
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
