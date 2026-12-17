using HealthTracker181486.View;

namespace HealthTracker181486
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("Profile", typeof(Profile));
            Routing.RegisterRoute("EditProfile", typeof(EditProfile));
            Routing.RegisterRoute("MetricDetail", typeof(MetricDetailPage));
            Routing.RegisterRoute("ExerciseList", typeof(ExerciseList));
            Routing.RegisterRoute("AddExercise", typeof(AddExercise));
            Routing.RegisterRoute("ExerciseActive", typeof(ExerciseActive));
            Routing.RegisterRoute("SetGoal", typeof(SetGoal));
            Routing.RegisterRoute("Goals", typeof(Goals));
            Routing.RegisterRoute("Settings", typeof(Settings));
            Routing.RegisterRoute("About", typeof(About));
            Routing.RegisterRoute("CreateProfile", typeof(EditProfile));
            Routing.RegisterRoute("LogWorkout", typeof(LogWorkout));
            Routing.RegisterRoute("Measurements", typeof(Measurements));
            Routing.RegisterRoute("AddMeasurement", typeof(AddMeasurement));

        }

        protected override void OnNavigated(ShellNavigatedEventArgs args)
        {
            base.OnNavigated(args);
            App.UpdateStatusBar();
        }
    }
}
