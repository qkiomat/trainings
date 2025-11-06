using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using MyTrainings.Data;
using MyTrainings.Models;
using System.Collections.ObjectModel;

namespace MyTrainings.ViewModels;

[QueryProperty(nameof(WorkoutId), "id")]
[QueryProperty(nameof(SelectedExercise), "SelectedExercise")]
public partial class WorkoutDetailViewModel : BaseViewModel
{
    private readonly TrainingContext _context;

    [ObservableProperty]
    int workoutId;

    [ObservableProperty]
    string name = string.Empty;

    [ObservableProperty]
    DateTime date = DateTime.Now;

    [ObservableProperty]
    string notes = string.Empty;

    [ObservableProperty]
    Exercise? selectedExercise;

    public ObservableCollection<WorkoutExercise> WorkoutExercises { get; } = new();

    public WorkoutDetailViewModel(TrainingContext context)
    {
        _context = context;
        Title = "Деталі тренування";
    }

    partial void OnSelectedExerciseChanged(Exercise? value)
    {
        if (value != null)
        {
            AddExercise(value);
            SelectedExercise = null;
        }
    }

    [RelayCommand]
    async Task LoadWorkout()
    {
        if (WorkoutId == 0) return;

        var workout = await _context.Workouts
            .Include(w => w.WorkoutExercises)
            .ThenInclude(we => we.Exercise)
            .FirstOrDefaultAsync(w => w.Id == WorkoutId);

        if (workout != null)
        {
            Name = workout.Name;
            Date = workout.Date;
            Notes = workout.Notes;
            
            WorkoutExercises.Clear();
            foreach (var we in workout.WorkoutExercises)
                WorkoutExercises.Add(we);
        }


    }

    [RelayCommand]
    async Task AddExerciseFromSelection()
    {
        await Shell.Current.GoToAsync("exerciseselection");
    }

    [RelayCommand]
    async Task SaveWorkout()
    {
        try
        {
            IsBusy = true;

            Workout workout;
            if (WorkoutId == 0)
            {
                workout = new Workout();
                _context.Workouts.Add(workout);
            }
            else
            {
                workout = await _context.Workouts
                    .Include(w => w.WorkoutExercises)
                    .FirstAsync(w => w.Id == WorkoutId);
                
                _context.WorkoutExercises.RemoveRange(workout.WorkoutExercises);
            }

            workout.Name = Name;
            workout.Date = Date;
            workout.Notes = Notes;

            foreach (var we in WorkoutExercises)
            {
                workout.WorkoutExercises.Add(new WorkoutExercise
                {
                    ExerciseId = we.ExerciseId,
                    Sets = we.Sets,
                    Reps = we.Reps,
                    Weight = we.Weight,
                    Duration = we.Duration
                });
            }

            await _context.SaveChangesAsync();
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    void AddExercise(Exercise exercise)
    {
        WorkoutExercises.Add(new WorkoutExercise
        {
            ExerciseId = exercise.Id,
            Exercise = exercise,
            Sets = 1,
            Reps = 10
        });
    }

    [RelayCommand]
    void RemoveExercise(WorkoutExercise workoutExercise)
    {
        WorkoutExercises.Remove(workoutExercise);
    }

    [RelayCommand]
    void DuplicateExercise(WorkoutExercise workoutExercise)
    {
        WorkoutExercises.Add(new WorkoutExercise
        {
            ExerciseId = workoutExercise.ExerciseId,
            Exercise = workoutExercise.Exercise,
            Sets = workoutExercise.Sets,
            Reps = workoutExercise.Reps,
            Weight = workoutExercise.Weight,
            Duration = workoutExercise.Duration
        });
    }
}