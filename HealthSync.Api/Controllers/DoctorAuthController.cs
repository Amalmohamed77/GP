using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Application.Services;
using HealthSync.core.Abstractions.Application.Interfaces;
using HealthSync.Core.consts;
using HealthSync.Core.DTOs.AuthDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorAuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IPatientService _patientService;
        public DoctorAuthController(IAuthService authService, IPatientService patientService)
        {
            _authService = authService;
            _patientService = patientService;
        }

        [HttpPost("register_profile")]
        public async Task<IActionResult> RegisterAsync([FromBody] DoctorRegisterModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _authService.RegisterProfileAsync(model,UserTypesEnum.Doctor.Name);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [Authorize(Roles = RoleConstants.Doctor)]
        [HttpGet("AcceptPermissionToken")]
        public async Task<IActionResult> AcceptPermissionTokentoHistory([FromQuery] string token)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            bool result = await _patientService.AcceptPermissionTokenToHistoryAsDoctor(token);
            if (result)
            {
                return Ok(result);
            }
            return BadRequest("An error occurred while accepting the permission token.");
            
        }
    }
}