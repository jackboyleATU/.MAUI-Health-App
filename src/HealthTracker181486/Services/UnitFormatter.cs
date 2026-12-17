using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTracker181486.Services
{
    public static class UnitFormatter
    {
        public static string Weight(double kg, UnitSystem units) =>
            units == UnitSystem.Imperial ? $"{kg * 2.20462:0.#} lb" : $"{kg:0.#} kg";

        public static string Height(double cm, UnitSystem units)
        {
            if (units == UnitSystem.Metric) return $"{cm:0} cm";
            int inches = (int)Math.Round(cm / 2.54);
            return $"{inches / 12}' {inches % 12}\"";
        }

        public static string Distance(double km, UnitSystem units) =>
            units == UnitSystem.Imperial ? $"{km * 0.621371:0.##} mi" : $"{km:0.##} km";
    }
}
