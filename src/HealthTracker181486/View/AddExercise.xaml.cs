using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class AddExercise : ContentPage
{
    readonly AddExerciseViewModel _viewModel;

    public AddExercise(AddExerciseViewModel viewModel)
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