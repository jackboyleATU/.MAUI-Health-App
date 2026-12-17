using HealthTracker181486.ViewModels;

namespace HealthTracker181486.View;

public partial class Settings : ContentPage
{
    public Settings(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}