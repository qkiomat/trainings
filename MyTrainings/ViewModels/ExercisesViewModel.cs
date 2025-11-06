using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using MyTrainings.Data;
using MyTrainings.Models;
using System.Collections.ObjectModel;

namespace MyTrainings.ViewModels;

public partial class ExercisesViewModel : BaseViewModel
{
    private readonly TrainingContext _context;

    public ObservableCollection<Exercise> Exercises { get; } = new();

    public ExercisesViewModel(TrainingContext context)
    {
        _context = context;
        Title = "Вправи";
    }

    [RelayCommand]
    async Task LoadExercises()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            Exercises.Clear();

            var exercises = await _context.Exercises
                .OrderBy(e => e.Name)
                .ToListAsync();

            foreach (var exercise in exercises)
                Exercises.Add(exercise);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    async Task AddExercise()
    {
        await Shell.Current.GoToAsync("//exercises/add");
    }

    [RelayCommand]
    async Task EditExercise(Exercise exercise)
    {
        await Shell.Current.GoToAsync($"//exercises/edit?id={exercise.Id}");
    }
}