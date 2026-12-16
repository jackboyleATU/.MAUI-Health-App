using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class MetricDetailPage : ContentPage
{
    readonly MetricDetailViewModel _viewModel;

    public MetricDetailPage(MetricDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);

        // Heart rate has no goal, so it has no "Set goal" menu item
        if (!_viewModel.HasGoal)
            ToolbarItems.Remove(SetGoalItem);
    }
}