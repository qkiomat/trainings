using MyTrainings.ViewModels;

namespace MyTrainings.Views;

public partial class WorkoutsPage : ContentPage
{
    public WorkoutsPage(WorkoutsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is WorkoutsViewModel vm)
        {
            await vm.LoadWorkoutsCommand.ExecuteAsync(null);
        }
    }
}