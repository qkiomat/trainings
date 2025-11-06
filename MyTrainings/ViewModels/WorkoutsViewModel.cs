using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using MyTrainings.Data;
using MyTrainings.Models;
using System.Collections.ObjectModel;

namespace MyTrainings.ViewModels;

public partial class WorkoutsViewModel : BaseViewModel
{
    private readonly TrainingContext _context;

    public ObservableCollection<Workout> Workouts { get; } = new();

    public WorkoutsViewModel(TrainingContext context)
    {
        _context = context;
        Title = "Тренування";
    }

    [RelayCommand]
    async Task LoadWorkouts()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            Workouts.Clear();

            var workouts = await _context.Workouts
                .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
                .OrderByDescending(w => w.Date)
                .ToListAsync();

            foreach (var workout in workouts)
                Workouts.Add(workout);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    async Task AddWorkout()
    {
        await Shell.Current.GoToAsync("//workouts/add");
    }

    [RelayCommand]
    async Task EditWorkout(Workout workout)
    {
        await Shell.Current.GoToAsync($"//workouts/edit?id={workout.Id}");
    }

    [RelayCommand]
    async Task DeleteWorkout(Workout workout)
    {
        try
        {
            IsBusy = true;
            _context.Workouts.Remove(workout);
            await _context.SaveChangesAsync();
            Workouts.Remove(workout);
        }
        finally
        {
            IsBusy = false;
        }
    }
}