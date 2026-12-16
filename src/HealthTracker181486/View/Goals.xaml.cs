using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class Goals : ContentPage
{
    readonly GoalsViewModel _viewModel;

    public Goals(GoalsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Reloads after returning from Set Goal
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}