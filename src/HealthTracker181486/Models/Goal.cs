using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace HealthTracker181486.Models
{
    /// <summary>A user's daily target for one goal type. Changing a goal deactivates the old row and adds a new one, so past targets are kept.</summary>


    [Table("Goal")]
    public class Goal
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }

        [Indexed]
        public int GoalTypeId { get; set; }

        public int TargetValue { get; set; }
        public bool ReminderEnabled { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
