using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using MyTrainings.Data;
using MyTrainings.Models;
using System.Collections.ObjectModel;

namespace MyTrainings.ViewModels;

public partial class ExerciseSelectionViewModel : BaseViewModel
{
    private readonly TrainingContext _context;

    public ObservableCollection<Exercise> Exercises { get; } = new();

    public ExerciseSelectionViewModel(TrainingContext context)
    {
        _context = context;
        Title = "Вибрати вправу";
    }

    [RelayCommand]
    async Task LoadExercises()
    {
        var exercises = await _context.Exercises.OrderBy(e => e.Name).ToListAsync();
        Exercises.Clear();
        foreach (var exercise in exercises)
            Exercises.Add(exercise);
    }

    [RelayCommand]
    async Task SelectExercise(Exercise exercise)
    {
        await Shell.Current.GoToAsync("..", new Dictionary<string, object>
        {
            ["SelectedExercise"] = exercise
        });
    }
}