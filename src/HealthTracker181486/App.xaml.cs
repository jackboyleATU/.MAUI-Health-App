using HealthTracker181486.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HealthTracker181486
{
    public partial class App : Application
    {
        public App(ISettingsService settings)
        {
            InitializeComponent();
            ApplyTheme(settings.Theme);
        }

        public static void ApplyTheme(ThemePreference theme) =>
            Current!.UserAppTheme = theme switch
            {
                ThemePreference.Light => AppTheme.Light,
                ThemePreference.Dark => AppTheme.Dark,
                _ => AppTheme.Unspecified
            };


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
    }
}