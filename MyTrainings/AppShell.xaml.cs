using MyTrainings.Views;

namespace MyTrainings;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute("workouts/add", typeof(WorkoutDetailPage));
        Routing.RegisterRoute("workouts/edit", typeof(WorkoutDetailPage));
        Routing.RegisterRoute("exercises/add", typeof(ExerciseDetailPage));
        Routing.RegisterRoute("exercises/edit", typeof(ExerciseDetailPage));
        Routing.RegisterRoute("exerciseselection", typeof(ExerciseSelectionPage));
    }
}