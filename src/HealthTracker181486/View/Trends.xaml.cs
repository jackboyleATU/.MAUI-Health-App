using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class Trends : ContentPage
{
    readonly TrendsViewModel _viewModel;

    public Trends(TrendsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Recalculates when you come back to the tab, e.g. after logging a workout
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}