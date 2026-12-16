using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Models;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class SetGoalViewModel : ObservableObject, IQueryAttributable
    {
        readonly IGoalService _goals;
        string? _requestedGoal;

        public SetGoalViewModel(IGoalService goals) => _goals = goals;

        public ObservableCollection<GoalType> GoalTypes { get; } = new();

        [ObservableProperty] string title = "Set goal";
        [ObservableProperty] GoalType? selectedType;
        [ObservableProperty] string? targetText;
        [ObservableProperty] bool reminderEnabled = true;
        [ObservableProperty] string unitText = string.Empty;
        [ObservableProperty] string hintText = "Choose a goal to see the allowed range";
        [ObservableProperty] string? typeError;
        [ObservableProperty] string? targetError;
        [ObservableProperty] bool isBusy;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("goal", out var goal))
                _requestedGoal = goal?.ToString();
        }

        [RelayCommand]
        async Task LoadAsync()
        {
            if (GoalTypes.Count > 0) return;
            foreach (var type in await _goals.GetGoalTypesAsync())
                GoalTypes.Add(type);

            SelectedType = GoalTypes.FirstOrDefault(t => t.Name == _requestedGoal);
            if (SelectedType is not null)
                Title = $"Edit {SelectedType.Name.ToLower()} goal";
        }

        async partial void OnSelectedTypeChanged(GoalType? value)
        {
            TypeError = null;
            if (value is null) return;

            UnitText = IsSleep(value) ? "hours" : value.Unit;
            HintText = $"Between {GoalService.FormatTarget(value, value.MinTarget)} and {GoalService.FormatTarget(value, value.MaxTarget)}";

            var current = (await _goals.GetProgressAsync(DateTime.Today)).FirstOrDefault(p => p.Type.Id == value.Id);
            double target = current?.Target ?? value.DefaultTarget;
            TargetText = IsSleep(value) ? (target / 60).ToString("0.#") : target.ToString("0");
            ReminderEnabled = current?.Goal.ReminderEnabled ?? true;
        }

        partial void OnTargetTextChanged(string? value) => TargetError = null;

        [RelayCommand]
        async Task SaveAsync()
        {
            TypeError = SelectedType is null ? "Please choose a goal" : null;
            if (SelectedType is null) return;

            var (target, error) = GoalService.ParseTarget(SelectedType, TargetText);
            TargetError = error;
            if (target is null) return;

            IsBusy = true;
            try
            {
                await _goals.SetGoalAsync(SelectedType.Id, target.Value, ReminderEnabled);
                await Shell.Current.GoToAsync("..");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        Task CancelAsync() => Shell.Current.GoToAsync("..");

        static bool IsSleep(GoalType type) => type.Unit == "minutes";
    }
}
