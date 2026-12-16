using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Models;
using HealthTracker181486.Services;
using System.Security.Cryptography.X509Certificates;

namespace HealthTracker181486.ViewModels
{
    public partial class ExerciseActiveViewModel : ObservableObject, IQueryAttributable
    {
        readonly IExerciseService _exercise;
        readonly Stopwatch _stopwatch = new();
        readonly IDispatcherTimer _timer;
        ExerciseType? _type;

        public ExerciseActiveViewModel(IExerciseService exercise)
        {
            _exercise = exercise;
            _timer = Application.Current!.Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(50);
            _timer.Tick += (_, _) => UpdateDisplay();
        }

        [ObservableProperty] string exerciseName = "Exercise";
        [ObservableProperty] string timeText = "00:00";
        [ObservableProperty] string hundredthsText = ".00";
        [ObservableProperty] bool isRunning;
        [ObservableProperty] bool hasStarted;
        [ObservableProperty] bool isSaving;

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("exercise", out var value) && value is string name)
            {
                ExerciseName = Uri.UnescapeDataString(name);
                _type = await _exercise.GetExerciseTypeAsync(ExerciseName);
            }
        }

        [RelayCommand]
        void StartPause()
        {
            if (_stopwatch.IsRunning) { _stopwatch.Stop(); _timer.Stop(); }
            else { _stopwatch.Start(); _timer.Start(); HasStarted = true; }
            IsRunning = _stopwatch.IsRunning;
        }

        [RelayCommand]
        void Reset()
        {
            _stopwatch.Reset();
            _timer.Stop();
            IsRunning = HasStarted = false;
            UpdateDisplay();
        }

        [RelayCommand]
        async Task FinishAsync()
        {
            var elapsed = _stopwatch.Elapsed;
            if (elapsed < TimeSpan.FromMinutes(1))
            {
                await Shell.Current.DisplayAlertAsync("Too short", "Record at least 1 minute of exercise before finishing.", "OK");
                return;
            }
            if (_type is null) return;

            _stopwatch.Stop();
            _timer.Stop();
            IsRunning = false;

            double? distance = null;
            if (_type.TracksDistance)
            {
                string? answer = await Shell.Current.DisplayPromptAsync("Distance", $"How far did you go? (km)", accept: "Save", cancel: "Skip", keyboard: Keyboard.Numeric);
                if (double.TryParse(answer, NumberStyles.Float, CultureInfo.CurrentCulture, out double km) && km is > 0 and <= 300)
                    distance = km;
            }

            IsSaving = true;
            try
            {
                await _exercise.LogSessionAsync(_type.Id, DateTime.Now - elapsed, elapsed, distance);
                await Shell.Current.GoToAsync("//MainPage/ExerciseList");
            }
            finally
            {
                IsSaving = false;
            }
        }

        public void StopTimer() => _timer.Stop();

        void UpdateDisplay()
        {
            var t = _stopwatch.Elapsed;
            TimeText = t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss") : t.ToString(@"mm\:ss");
            HundredthsText = "." + (t.Milliseconds / 10).ToString("00");
        }
    }
}
