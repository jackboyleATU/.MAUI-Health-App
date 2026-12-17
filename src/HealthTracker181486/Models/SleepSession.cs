using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTracker181486.Models
{
    /// <summary>One period of sleep. Its minutes count towards the day it ended on.</summary>

    [Table("SleepSession")]
    public class SleepSession
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }

        [Indexed]
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }  
        public DataSource Source { get; set; } = DataSource.Manual;

        [Ignore]
        public int DurationMinutes => (int)(EndTime - StartTime).TotalMinutes;
    }
}
