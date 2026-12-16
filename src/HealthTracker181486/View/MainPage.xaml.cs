using HealthTracker181486.ViewModels;

namespace HealthTracker181486
{
    public partial class MainPage : ContentPage
    {
        readonly DashboardViewModel _viewModel;

        public MainPage(DashboardViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
        }

        // Runs every time the dashboard is shown, so it refreshes after logging or editing
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadCommand.ExecuteAsync(null);
        }
    }
}