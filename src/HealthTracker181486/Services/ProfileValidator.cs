using HealthTracker181486.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace HealthTracker181486.Services
{
    public static class ProfileValidator
    {
        public const int MinimumAge = 13;

        static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public static Dictionary<string, string> Validate(string? name, string? email, DateTime dateOfBirth, Sex sex, double? heightCm, double? weightKg, DateTime today)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(name))
                errors["Name"] = "Please enter your name";

            if (string.IsNullOrWhiteSpace(email) || !EmailPattern.IsMatch(email.Trim()))
                errors["Email"] = "Please enter a valid email address";

            if (dateOfBirth.Date > today.Date.AddYears(-MinimumAge))
                errors["DateOfBirth"] = $"You must be at least {MinimumAge} years old";

            if (sex == Sex.NotSpecified)
                errors["Sex"] = "Please select an option";

            if (heightCm is null or < 50 or > 250)
                errors["Height"] = "Enter 50-250 cm";

            if (weightKg is null or < 20 or > 300)
                errors["Weight"] = "Enter 20-300 kg";

            return errors;
        }
    }
}
