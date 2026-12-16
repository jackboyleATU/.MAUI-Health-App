using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class ExerciseActive : ContentPage
{
    readonly ExerciseActiveViewModel _viewModel;

    public ExerciseActive(ExerciseActiveViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.StopTimer();
    }
}