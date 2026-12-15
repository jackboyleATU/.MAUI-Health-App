using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTracker181486.Services
{
    public enum UnitSystem { Metric = 0, Imperial = 1 }
    public enum ThemePreference { System = 0, Light = 1, Dark = 2 }
    
    public interface ISettingsService
    {
        UnitSystem Units { get; set; }
        ThemePreference Theme { get; set; }
        DayOfWeek WeekStart { get; set; }
        bool RemindersEnabled { get; set; }
        TimeSpan ReminderTime { get; set; }
        bool GoalAlertsEnabled { get; set; }
    }

    public class SettingsService : ISettingsService
    {
        readonly IPreferences _preferences;

        public SettingsService(IPreferences preferences)
        {
            _preferences = preferences;
        }

        public UnitSystem Units
        {
            get => (UnitSystem)_preferences.Get(nameof(Units), (int)UnitSystem.Metric);
            set => _preferences.Set(nameof(Units), (int)value);
        }

        public ThemePreference Theme
        {
            get => (ThemePreference)_preferences.Get(nameof(Theme), (int)ThemePreference.Dark);
            set => _preferences.Set(nameof(Theme), (int)value);
        }

        public DayOfWeek WeekStart
        {
            get => (DayOfWeek)_preferences.Get(nameof(WeekStart), (int)DayOfWeek.Monday);
            set => _preferences.Set(nameof(WeekStart), (int)value);
        }

        public bool RemindersEnabled
        {
            get => _preferences.Get(nameof(RemindersEnabled), true);
            set => _preferences.Set(nameof(RemindersEnabled), value);
        }

        public TimeSpan ReminderTime
        {
            get => TimeSpan.FromTicks(_preferences.Get(nameof(ReminderTime), TimeSpan.FromHours(19).Ticks));
            set => _preferences.Set(nameof(ReminderTime), value.Ticks);
        }

        public bool GoalAlertsEnabled
        {
            get => _preferences.Get(nameof(GoalAlertsEnabled), true);
            set => _preferences.Set(nameof(GoalAlertsEnabled), value);
        }

    }
}
