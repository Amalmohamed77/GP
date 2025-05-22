using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;

namespace HealthSync.Core.Interfaces.Services
{
    public interface IUserService
    {
        // Task<User> AddUserAsync(User user, string password);
        Task<User> GetUserByIdAsync(string userId);
        Task<bool> AssignRoleToUserAsync(User user, string role, object roleSpecificData);

        /// Checks if a user is assigned a specific role.
        Task<bool> CheckUserRoleAsync(string userId, string roleName);
        
    }
}