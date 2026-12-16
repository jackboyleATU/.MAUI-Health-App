using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class LogWorkout : ContentPage
{
    readonly LogWorkoutViewModel _viewModel;

    public LogWorkout(LogWorkoutViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Loads the exercise types for the picker and the user's weight for the calorie estimate
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}