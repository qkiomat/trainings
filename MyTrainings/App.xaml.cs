using MyTrainings.Data;

namespace MyTrainings;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override async void OnStart()
    {
        base.OnStart();
        
        // Initialize database
        using var context = new TrainingContext();
        await context.Database.EnsureCreatedAsync();
    }
}