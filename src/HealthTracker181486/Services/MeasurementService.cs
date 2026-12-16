using System;
using System.Collections.Generic;
using System.Text;
using HealthTracker181486.Data;
using HealthTracker181486.Models;

namespace HealthTracker181486.Services
{
    public record MeasurementHistoryItem(HealthMeasurement Measurement, MeasurementType Type)
    {
        public DateTime RecordedLocal => DateTime.SpecifyKind(Measurement.RecordedAt, DateTimeKind.Utc).ToLocalTime();
        public string ValueText => $"{Measurement.Value:0.##} {Type.Unit}";
        public string DateText => RecordedLocal.ToString("ddd d MMM, HH:mm");
    }

    public interface IMeasurementService
    {
        Task<List<MeasurementType>> GetMeasurementTypesAsync();
        Task<HealthMeasurement> AddMeasurementAsync(int measurementTypeId, double value, DateTime recordedLocal);

        Task<List<MeasurementHistoryItem>> GetHistoryAsync(bool manualOnly = true, int count = 50);

        Task DeleteMeasurementAsync(HealthMeasurement measurement);
    }

    public class MeasurementService : IMeasurementService
    {
        readonly IProfileService _profile;
        readonly HealthMeasurementRepository _measurements;
        readonly IRepository<MeasurementType> _types;

        public MeasurementService(IProfileService profile, HealthMeasurementRepository measurements, IRepository<MeasurementType> types)
        {
            _profile = profile;
            _measurements = measurements;
            _types = types;
        }

        public Task<List<MeasurementType>> GetMeasurementTypesAsync() =>
            _types.GetAllAsync();

        public async Task<HealthMeasurement> AddMeasurementAsync(int measurementTypeId, double value, DateTime recordedLocal)
        {
            var measurement = new HealthMeasurement
            {
                UserId = await _profile.GetCurrentUserIdAsync(),
                MeasurementTypeId = measurementTypeId,
                Value = value,
                RecordedAt = recordedLocal.ToUniversalTime(),
                Source = DataSource.Manual
            };
            await _measurements.InsertAsync(measurement);
            return measurement;
        }

        public async Task<List<MeasurementHistoryItem>> GetHistoryAsync(bool manualOnly = true, int count = 50)
        {
            int userId = await _profile.GetCurrentUserIdAsync();
            var types = (await _types.GetAllAsync()).ToDictionary(t => t.Id);
            var rows = await _measurements.GetRecentAsync(userId, count, manualOnly ? DataSource.Manual : null);

            return rows.Where(m => types.ContainsKey(m.MeasurementTypeId)).Select(m => new MeasurementHistoryItem(m, types[m.MeasurementTypeId])).ToList();
        }

        public Task DeleteMeasurementAsync(HealthMeasurement measurement) => _measurements.DeleteAsync(measurement);

        public static Dictionary<string, string> ValidateMeasurement(MeasurementType? type, double? value, DateTime recordedLocal, DateTime now)
        {
            var errors = new Dictionary<string, string>();

            if (type is null)
                errors["Type"] = "Please choose a measurement";
            else if (value is null || value < type.MinValue || value > type.MaxValue)
                errors["Value"] = $"Enter a value between {type.MinValue:0.#} and {type.MaxValue:0.#} {type.Unit}";

            if (recordedLocal > now)
                errors["RecordedAt"] = "The time can't be in the future";

            return errors;
        }
    }
}
