using MyTrainings.ViewModels;

namespace MyTrainings.Views;

public partial class ExerciseDetailPage : ContentPage
{
    public ExerciseDetailPage(ExerciseDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ExerciseDetailViewModel vm)
        {
            await vm.LoadExerciseCommand.ExecuteAsync(null);
        }
    }
}