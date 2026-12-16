using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class Measurements : ContentPage
{
    readonly MeasurementsViewModel _viewModel;

    public Measurements(MeasurementsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Reloads after returning from Add Measurement, so the new reading shows at the top
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await _viewModel.LoadCommand.ExecuteAsync(null);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Load failed", ex.ToString(), "OK");   // temporary
        }
    }
}