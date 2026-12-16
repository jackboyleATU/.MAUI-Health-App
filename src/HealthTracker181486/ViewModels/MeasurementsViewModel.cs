using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class MeasurementsViewModel : ObservableObject
    {
        readonly IMeasurementService _measurements;

        public MeasurementsViewModel(IMeasurementService measurements) => _measurements = measurements;

        public ObservableCollection<MeasurementHistoryItem> Items { get; } = new();

        [ObservableProperty] bool includeWearable;

        async partial void OnIncludeWearableChanged(bool value) => await LoadAsync();

        [RelayCommand]
        async Task LoadAsync()
        {
            var rows = await _measurements.GetHistoryAsync(manualOnly: !IncludeWearable);
            Items.Clear();
            foreach (var row in rows)
                Items.Add(row);
        }

        [RelayCommand]
        Task AddAsync() => Shell.Current.GoToAsync("AddMeasurement");

        [RelayCommand]
        async Task DeleteAsync(MeasurementHistoryItem item)
        {
            bool confirm = await Shell.Current.DisplayAlertAsync("Delete reading?", $"{item.Type.Name} {item.ValueText} on {item.DateText}", "Delete", "Cancel");
            if (!confirm) return;

            await _measurements.DeleteMeasurementAsync(item.Measurement);
            Items.Remove(item);
        }
    }
}
