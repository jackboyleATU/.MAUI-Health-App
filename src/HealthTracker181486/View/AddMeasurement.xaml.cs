using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class AddMeasurement : ContentPage
{
    readonly AddMeasurementViewModel _viewModel;

    public AddMeasurement(AddMeasurementViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Loads the measurement types for the picker
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}