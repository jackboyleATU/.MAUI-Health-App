using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class Profile : ContentPage
{
    readonly ProfileViewModel _viewModel;

    public Profile(ProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Reload every time, so returning from Edit Profile shows the new details
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}