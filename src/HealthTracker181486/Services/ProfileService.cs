using System;
using System.Collections.Generic;
using System.Text;
using HealthTracker181486.Models;
using HealthTracker181486.Data;

namespace HealthTracker181486.Services
{
    public class ProfileService : IProfileService
    {
        readonly HealthDatabase _database;
        readonly IRepository<User> _users;
        readonly IRepository<GoalType> _goalTypes;
        readonly GoalRepository _goals;

        User? _currentUser;

        public ProfileService(HealthDatabase database, IRepository<User> users, IRepository<GoalType> goalTypes, GoalRepository goals)
        {
            _database = database;
            _users = users;
            _goalTypes = goalTypes;
            _goals = goals;
        }

        public async Task<User?> GetCurrentUserAsync()
        {
            if (_currentUser is null)
                _currentUser = (await _users.GetAllAsync()).FirstOrDefault();
            return _currentUser;
        }

        public async Task<bool> HasProfileAsync() => await GetCurrentUserAsync() is not null;

        public async Task<int> GetCurrentUserIdAsync()
        {
            var user = await GetCurrentUserAsync() ?? throw new InvalidOperationException("No profile has been created yet.");
            return user.Id;
        }

        public async Task<User> CreateProfileAsync(User user, bool generateSampleData = true)
        {
            if (await HasProfileAsync())
                throw new InvalidOperationException("A profile already exists.");

            user.CreatedAt = DateTime.UtcNow;
            await _users.InsertAsync(user);

            foreach (var type in await _goalTypes.GetAllAsync())
            {
                await _goals.InsertAsync(new Goal
                {
                    UserId = user.Id,
                    GoalTypeId = type.Id,
                    TargetValue = type.DefaultTarget
                });
            }

            if (generateSampleData)
            {
                var db = await _database.GetConnectionAsync();
                await SampleDataGenerator.GenerateAsync(db, user.Id);
            }

            _currentUser = user;
            return user;
        }

        public async Task UpdateProfileAsync(User user)
        {
            await _users.UpdateAsync(user);
            _currentUser = user;
        }

        public async Task DeleteAllDataAsync()
        {
            var db = await _database.GetConnectionAsync();
            await db.RunInTransactionAsync(tran =>
            {
                tran.DeleteAll<HealthMeasurement>();
                tran.DeleteAll<ActivityInterval>();
                tran.DeleteAll<SleepSession>();
                tran.DeleteAll<ExerciseSession>();
                tran.DeleteAll<Goal>();
                tran.DeleteAll<User>();

            });
            _currentUser = null;
        }
    }
}
