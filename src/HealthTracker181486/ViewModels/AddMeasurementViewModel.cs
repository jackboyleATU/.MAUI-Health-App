using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Models;
using HealthTracker181486.Services;
using Microsoft.Maui.Layouts;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace HealthTracker181486.ViewModels
{
    public partial class AddMeasurementViewModel : ObservableObject
    {
        readonly IMeasurementService _measurements;

        public AddMeasurementViewModel(IMeasurementService measurements) => _measurements = measurements;

        public ObservableCollection<MeasurementType> Types { get; } = new();
        public DateTime Today => DateTime.Today;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(UnitText), nameof(HintText))]
        MeasurementType? selectedType;

        [ObservableProperty] string? valueText;
        [ObservableProperty] DateTime? date = DateTime.Today;
        [ObservableProperty] TimeSpan? time = DateTime.Now.TimeOfDay;
        [ObservableProperty] string? typeError;
        [ObservableProperty] string? valueError;
        [ObservableProperty] string? timeError;
        [ObservableProperty] bool isBusy;

        public string UnitText => SelectedType?.Unit ?? string.Empty;
        public string HintText => SelectedType is null ? string.Empty : $"Between {SelectedType.MinValue:0.#} and {SelectedType.MaxValue:0.#} {SelectedType.Unit}";

        [RelayCommand]
        async Task LoadAsync()
        {
            if (Types.Count > 0) return;
            foreach (var type in await _measurements.GetMeasurementTypesAsync())
                Types.Add(type);
        }

        [RelayCommand]
        async Task SaveAsync()
        {
            double? value = double.TryParse(ValueText, NumberStyles.Float, CultureInfo.CurrentCulture, out double v) ? v : null;
            var recorded = (Date ?? DateTime.Today) + (Time ?? TimeSpan.Zero);

            var errors = MeasurementService.ValidateMeasurement(SelectedType, value, recorded, DateTime.Now);
            TypeError = errors.GetValueOrDefault("Type");
            ValueError = errors.GetValueOrDefault("Value");
            TimeError = errors.GetValueOrDefault("RecordedAt");
            if (errors.Count > 0) return;

            IsBusy = true;
            try
            {
                await _measurements.AddMeasurementAsync(SelectedType!.Id, value!.Value, recorded);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Save failed", ex.ToString(), "OK");   // temporary
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        Task CancelAsync() => Shell.Current.GoToAsync("..");
    }
}
