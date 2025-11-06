using Microsoft.Extensions.Logging;
using MyTrainings.Data;
using MyTrainings.ViewModels;
using MyTrainings.Views;

namespace MyTrainings;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Database
        builder.Services.AddDbContext<TrainingContext>();

        // ViewModels
        builder.Services.AddTransient<WorkoutsViewModel>();
        builder.Services.AddTransient<ExercisesViewModel>();
        builder.Services.AddTransient<WorkoutDetailViewModel>();
        builder.Services.AddTransient<ExerciseDetailViewModel>();
        builder.Services.AddTransient<ExerciseSelectionViewModel>();

        // Views
        builder.Services.AddTransient<WorkoutsPage>();
        builder.Services.AddTransient<ExercisesPage>();
        builder.Services.AddTransient<WorkoutDetailPage>();
        builder.Services.AddTransient<ExerciseDetailPage>();
        builder.Services.AddTransient<ExerciseSelectionPage>();

        return builder.Build();
    }
}