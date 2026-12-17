using HealthTracker181486.Resources.Styles;
using HealthTracker181486.Services;

namespace HealthTracker181486
{
    public partial class App : Application
    {
        readonly ISettingsService _settings;

        public App(ISettingsService settings)
        {
            InitializeComponent();
            _settings = settings;
            ApplyTheme(settings.Theme);

            // If the user chose "System", follow the phone/PC switching between light and dark
            RequestedThemeChanged += (_, _) =>
            {
                if (_settings.Theme == ThemePreference.System)
                    ApplyTheme(ThemePreference.System);
            };
        }

        public static void ApplyTheme(ThemePreference theme)
        {
            var app = Current!;
            app.UserAppTheme = theme switch
            {
                ThemePreference.Light => AppTheme.Light,
                ThemePreference.Dark => AppTheme.Dark,
                _ => AppTheme.Unspecified
            };

            bool light = theme == ThemePreference.Light
                      || (theme == ThemePreference.System && app.PlatformAppTheme == AppTheme.Light);

            // Swap the theme dictionary; every DynamicResource using its keys updates live
            var merged = app.Resources.MergedDictionaries;
            var current = merged.FirstOrDefault(d => d is DarkTheme or LightTheme);
            if (current is not null) merged.Remove(current);
            merged.Add(light ? new LightTheme() : new DarkTheme());

            UpdateStatusBar();
        }


        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell()) { Title = "HealthTrack" };
#if WINDOWS
            // A sensible desktop size, and never so narrow that the phone layout breaks
            window.Width = 1200;
            window.Height = 850;
            window.MinimumWidth = 420;
            window.MinimumHeight = 640;
#endif
            return window;
        }

        public static void UpdateStatusBar()
        {
#if ANDROID
    var app = Current;
    if (app is null || app.Windows.Count == 0) return;   // too early: no screen yet

    if (app.Resources.TryGetValue("Background", out var value) && value is Color background)
    {
        CommunityToolkit.Maui.Core.Platform.StatusBar.SetColor(background);
// Dark icons on a light bar, light icons on a dark bar
CommunityToolkit.Maui.Core.Platform.StatusBar.SetStyle(background.GetLuminosity() > 0.5f
    ? CommunityToolkit.Maui.Core.StatusBarStyle.DarkContent
    : CommunityToolkit.Maui.Core.StatusBarStyle.LightContent);
    }
#endif
        }
    }
}