using System;
using System.Collections.Generic;
using System.Text;
using HealthTracker181486.Models;
using SQLite;

namespace HealthTracker181486.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(SQLiteAsyncConnection db)
        {
            // Lookup data only – the user, their goals and the sample data are
            // created when the user completes the Create Profile screen.
            if (await db.Table<GoalType>().CountAsync() > 0)
                return;

            await db.InsertAllAsync(new[]
            {
        new GoalType { Name = "Steps",    Unit = "steps",   MinTarget = 1000, MaxTarget = 50000, DefaultTarget = 6000 },
        new GoalType { Name = "Calories", Unit = "kcal",    MinTarget = 100,  MaxTarget = 3000,  DefaultTarget = 600 },
        new GoalType { Name = "Sleep",    Unit = "minutes", MinTarget = 60,   MaxTarget = 720,   DefaultTarget = 420 },
    });

            await db.InsertAllAsync(new[]
            {
        new MeasurementType { Name = "Heart rate",   Unit = "bpm", MinValue=40, MaxValue = 220 },
        new MeasurementType { Name = "Blood oxygen", Unit = "%", MinValue=70, MaxValue = 100 },
        new MeasurementType { Name = "Weight", Unit = "kg", MinValue = 20, MaxValue = 300 }
    });

            await db.InsertAllAsync(new[]
            {
        new ExerciseType { Name = "Walking",  IconValue = "walking.png",  MetValue = 3.5, TracksDistance = true },
        new ExerciseType { Name = "Running",  IconValue = "running.png",  MetValue = 9.8, TracksDistance = true },
        new ExerciseType { Name = "Cycling",  IconValue = "bike.png",     MetValue = 7.5, TracksDistance = true },
        new ExerciseType { Name = "Football", IconValue = "football.png", MetValue = 7.0, TracksDistance = false },
        new ExerciseType { Name = "Workout",  IconValue = "workout.png",  MetValue = 5.0, TracksDistance = false }
    });

        }
    }
}
