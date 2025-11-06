using Microsoft.EntityFrameworkCore;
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
        
        // Initialize database with fallback
        using var context = new TrainingContext();
        try
        {
            // Try migrations first (preserves data)
            await context.Database.MigrateAsync();
        }
        catch
        {
            // Fallback to simple creation if no migrations
            await context.Database.EnsureCreatedAsync();
        }
    }
}