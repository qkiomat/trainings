using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using MyTrainings.Data;
using MyTrainings.Models;

namespace MyTrainings.ViewModels;

[QueryProperty(nameof(ExerciseId), "id")]
public partial class ExerciseDetailViewModel : BaseViewModel
{
    private readonly TrainingContext _context;

    [ObservableProperty]
    int exerciseId;

    [ObservableProperty]
    string name = string.Empty;

    [ObservableProperty]
    string description = string.Empty;

    [ObservableProperty]
    string muscleGroup = string.Empty;

    public ExerciseDetailViewModel(TrainingContext context)
    {
        _context = context;
        Title = "Деталі вправи";
    }

    [RelayCommand]
    async Task LoadExercise()
    {
        if (ExerciseId == 0) return;

        var exercise = await _context.Exercises.FirstOrDefaultAsync(e => e.Id == ExerciseId);
        if (exercise != null)
        {
            Name = exercise.Name;
            Description = exercise.Description;
            MuscleGroup = exercise.MuscleGroup;
        }
    }

    [RelayCommand]
    async Task SaveExercise()
    {
        try
        {
            IsBusy = true;

            Exercise exercise;
            if (ExerciseId == 0)
            {
                exercise = new Exercise();
                _context.Exercises.Add(exercise);
            }
            else
            {
                exercise = await _context.Exercises.FirstAsync(e => e.Id == ExerciseId);
            }

            exercise.Name = Name;
            exercise.Description = Description;
            exercise.MuscleGroup = MuscleGroup;

            await _context.SaveChangesAsync();
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }
}