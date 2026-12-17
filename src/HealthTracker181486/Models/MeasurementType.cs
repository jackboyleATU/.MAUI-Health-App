using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTracker181486.Models
{
    /// <summary>Lookup table of measurement kinds with their unit and valid range. Adding a new kind of reading only needs a new row here.</summary>

    [Table("MeasurementType")]
    public class MeasurementType
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;

        public double MinValue { get; set; }
        public double MaxValue { get; set; }

        public override string ToString() => Name;   // what a Picker shows for this item
    }
}
