using MyTrainings.ViewModels;

namespace MyTrainings.Views;

public partial class ExerciseSelectionPage : ContentPage
{
    public ExerciseSelectionPage(ExerciseSelectionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ExerciseSelectionViewModel vm)
        {
            await vm.LoadExercisesCommand.ExecuteAsync(null);
        }
    }
}