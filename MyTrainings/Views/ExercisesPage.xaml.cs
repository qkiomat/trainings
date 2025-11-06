using MyTrainings.ViewModels;

namespace MyTrainings.Views;

public partial class ExercisesPage : ContentPage
{
    public ExercisesPage(ExercisesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ExercisesViewModel vm)
        {
            await vm.LoadExercisesCommand.ExecuteAsync(null);
        }
    }
}