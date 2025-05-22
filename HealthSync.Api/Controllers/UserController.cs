using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.AuthDTOs;
using HealthSync.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthSync.Api.Controllers
{
    
        [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // [HttpPost("{id}/assign-role")]
        // public async Task<IActionResult> AssignRoleToUser(string id, [FromBody] RoleAssignmentRequest request)
        // {
        //     var user = await _userService.GetUserByIdAsync(id);
        //     if (user == null)
        //         return NotFound("User not found.");

        //     var result = await _userService.AssignRoleToUserAsync(user, request.Role, request.RoleSpecificData);
        //     if (!result)
        //         return BadRequest("Failed to assign role to user.");

        //     return Ok("Role assigned successfully.");
        // }

        // [HttpPut("{id}/activate")]
        // public async Task<IActionResult> ActivateUser(int id)
        // {
        //     var result = await _userService.ActivateUserAsync(id);
        //     if (!result)
        //         return NotFound("User not found.");

        //     return Ok("User activated successfully.");
        // }

        // [HttpPut("{id}/deactivate")]
        // public async Task<IActionResult> DeactivateUser(int id)
        // {
        //     var result = await _userService.DeactivateUserAsync(id);
        //     if (!result)
        //         return NotFound("User not found.");

        //     return Ok("User deactivated successfully.");
        // }
    }
}