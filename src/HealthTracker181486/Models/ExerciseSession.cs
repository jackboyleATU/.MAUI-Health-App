using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace HealthTracker181486.Models
{
    /// <summary>A single workout, either timed with the stopwatch, logged manually or recorded by the wearable.</summary>

    [Table("ExerciseSession")]
    public class ExerciseSession
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }

        [Indexed]
        public int ExerciseTypeId { get; set; }

        [Indexed]
        public DateTime StartTime { get; set; }
        public int DurationSeconds { get; set; }

        public double? DistanceKm { get; set; }
        public int? Steps { get; set; }
        public int? CaloriesBurned { get; set; }

        public DataSource Source { get; set; } = DataSource.Manual;
    }
}
