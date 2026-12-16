using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class EditProfile : ContentPage
{
    readonly ProfileFormViewModel _viewModel;

    public EditProfile(ProfileFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);

        // Creating a profile is the first thing a new user does, so hide the back arrow
        Shell.SetBackButtonBehavior(this, new BackButtonBehavior
        {
            IsVisible = !_viewModel.IsCreating,
            IsEnabled = !_viewModel.IsCreating
        });
    }

    // Android's hardware back button: returning true means "handled, do nothing"
    protected override bool OnBackButtonPressed() =>
        _viewModel.IsCreating || base.OnBackButtonPressed();
}