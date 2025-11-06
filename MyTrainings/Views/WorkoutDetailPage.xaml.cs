using MyTrainings.ViewModels;

namespace MyTrainings.Views;

public partial class WorkoutDetailPage : ContentPage
{
    public WorkoutDetailPage(WorkoutDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is WorkoutDetailViewModel vm)
        {
            await vm.LoadWorkoutCommand.ExecuteAsync(null);
        }
    }
}