using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTracker181486.Services
{
    public enum HealthMetric { Steps, Calories, Sleep, HeartRate }

    public record HeartRateDay(float[] Min, float[] Max, int? Latest, int? Lowest, int? Highest, int? Resting);

    public record PeriodComparison(double CurrentAverage, double PreviousAverage)
    {
        public double? PercentChange => PreviousAverage == 0 ? null : (CurrentAverage - PreviousAverage) / PreviousAverage * 100;
    }

    public record PersonalBest(string Title, double Value, string Unit, DateTime Date);

}
