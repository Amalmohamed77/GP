using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using HealthSync.HealthSync.core.Models.Auth;
using Microsoft.Extensions.Logging;

namespace HealthSync.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserService> _logger;

        public UserService(IUnitOfWork unitOfWork, ILogger<UserService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // public async Task<User> AddUserAsync(User user, string password)
        // {
        //     var result = await _unitOfWork.UserManager.CreateAsync(user, password);
        //     if (!result.Succeeded)
        //     {
        //         throw new InvalidOperationException($"Failed to add user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        //     }

        //     return user;
        // }

        public async Task<bool> AssignRoleToUserAsync(User user, string role, object roleSpecificData)
    {
        try
        {
            // Assign the role
            user.UserType = role;
            await _unitOfWork.UserManager.UpdateAsync(user);

            // Create role-specific entity
            switch (role.ToLower())
            {
                case "doctor":
                    var doctorData = roleSpecificData as Doctor;
                    if (doctorData == null) throw new ArgumentException("Invalid doctor data.");

                    var doctor = new Doctor
                    {
                        Doctor_ID = user.Id,
                        Specialization = doctorData.Specialization,
                        YearsOfExp = doctorData.YearsOfExp
                    };
                    await _unitOfWork.Doctors.CreateAsync(doctor);
                    break;


                case "patient":
                    var patientData = roleSpecificData as Patient;
                    if (patientData == null) throw new ArgumentException("Invalid patient data.");

                    var patient = new Patient
                    {
                        Patient_ID = user.Id,
                        Category = patientData.Category
                    };
                    await _unitOfWork.Patients.CreateAsync(patient);
                    break;

                // case "clinicmanager":
                //     var clinicManagerData = roleSpecificData as ClinicManager;
                //     if (clinicManagerData == null) throw new ArgumentException("Invalid clinic manager data.");

                //     var manager = new ClinicManager
                //     {
                //         Manager_ID = user.Id,
                //         AccessLevel = clinicManagerData.AccessLevel
                //     };
                //     await _unitOfWork.ClinicManagers.AddAsync(manager);
                //     break;
                    
                
                default:
                    throw new ArgumentException("Invalid role specified.");
            }

            // Save changes
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while assigning a role.");
            return false;
        }
    }

        // public async Task<User> UpdateUserAsync(User user)
        // {
        //     var result = await _unitOfWork.UserManager.UpdateAsync(user);
        //     if (!result.Succeeded)
        //     {
        //         throw new InvalidOperationException($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        //     }

        //     return user;
        // }

        public async Task<User> GetUserByIdAsync(string userId)
        {
            var user = await _unitOfWork.UserManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found.");
            }

            return user;
        }

        // public async Task<IEnumerable<User>> GetAllUsersAsync()
        // {
        //     // ASP.NET Core Identity's UserManager does not have a method to directly fetch all users.
        //     // You can use UserManager.Users if it's IQueryable.
        //     return await Task.FromResult(_unitOfWork.UserManager.Users.ToList());
        // }

        public async Task<bool> CheckUserRoleAsync(string userId, string roleName)
        {
            var user = await _unitOfWork.UserManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found.");
            }

            return await _unitOfWork.UserManager.IsInRoleAsync(user, roleName);
        }
    }
}