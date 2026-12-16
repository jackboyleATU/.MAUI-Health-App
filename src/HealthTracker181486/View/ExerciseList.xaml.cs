using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class ExerciseList : ContentPage
{
    readonly ExerciseHistoryViewModel _viewModel;

    public ExerciseList(ExerciseHistoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Reloads every time the page appears, so a newly saved workout shows at the top
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}