using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class SetGoal : ContentPage
{
    readonly SetGoalViewModel _viewModel;

    public SetGoal(SetGoalViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}