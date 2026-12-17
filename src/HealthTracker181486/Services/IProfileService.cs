using System;
using System.Collections.Generic;
using System.Text;
using HealthTracker181486.Models;

namespace HealthTracker181486.Services
{
    public interface IProfileService
    {
        Task<bool> HasProfileAsync();

        Task<User?> GetCurrentUserAsync();

        Task<int> GetCurrentUserIdAsync();

        Task<User> CreateProfileAsync(User user, bool generateSampleData = true);

        Task UpdateProfileAsync(User user);

        Task DeleteAllDataAsync();
    }
}
