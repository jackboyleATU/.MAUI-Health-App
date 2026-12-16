using HealthTracker181486.Services;
using HealthTracker181486.View;


namespace HealthTracker181486
{
    public partial class MainPage : ContentPage
    {
        readonly IProfileService _profile;

        public MainPage(IProfileService profile)
        {
            InitializeComponent();
            _profile = profile;   
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (!await _profile.HasProfileAsync())
                await Shell.Current.GoToAsync("CreateProfile");
        }

        private async void OnTileTapped(object? sender, TappedEventArgs e)
        {
            if (e.Parameter is string route)
            {
                await Shell.Current.GoToAsync(route);
            }
        }

        private async void OnExerciseTapped(object? sender, TappedEventArgs e)
        {
            if (e.Parameter is string name)
            {
                await Shell.Current.GoToAsync($"ExerciseActive?exercise={Uri.EscapeDataString(name)}");
            }
        }

        private async void OnMoreTapped(object? sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync("AddExercise");
        }

        private async void OnProfileTapped(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("Profile");
        }

        private async void OnMenuTapped(object? sender, TappedEventArgs e)
        {
            string choice = await DisplayActionSheetAsync("Menu", "Cancel", null, "Settings", "About");

            if (choice == "Settings")
            {
                await Shell.Current.GoToAsync("Settings");
            }
            else if (choice == "About")
            {
                await Shell.Current.GoToAsync("About");
            }
        }
    }
}
