using System;
using System.Collections.Generic;
using System.Text;
using HealthTracker181486.Models;

namespace HealthTracker181486.Services
{
    public interface IHealthDataService
    {
        Task<DailySummary> GetDailySummaryAsync(DateTime date);

        Task<List<DailySummary>> GetDailySummariesAsync(DateTime firstDay, DateTime lastDay);

        Task<float[]> GetHalfHourSeriesAsync(DateTime date, HealthMetric metric);

        Task<HeartRateDay> GetHeartRateDayAsync(DateTime date);

        Task<PeriodComparison> ComparePeriodsAsync(HealthMetric metric, int days, DateTime lastDay);

        Task<List<PersonalBest>> GetPersonalBestsAsync();
    }
}
