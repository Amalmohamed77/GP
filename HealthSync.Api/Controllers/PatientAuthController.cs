using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Application.Services;
using HealthSync.core.Abstractions.Application.Interfaces;
using HealthSync.Core.DTOs.AuthDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using HealthSync.Core.consts;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientAuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IQrGeneratorService _qrGeneratorService;
        private readonly IPatientService _patientService;
        private readonly AppSettings _appSettings;

        public PatientAuthController(IAuthService authService, IQrGeneratorService qrGeneratorService,
            IPatientService patientService, IOptions<AppSettings> appSettings)
        {
            _authService = authService;
            _qrGeneratorService = qrGeneratorService;
            _patientService = patientService;
            _appSettings = appSettings.Value;
        }

        [Authorize]
        [HttpPost("register_profile")]
        public async Task<IActionResult> RegisterAsync([FromBody] PatientRegisterModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _authService.RegisterProfileAsync(model, RoleConstants.Patient);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [Authorize(Roles = RoleConstants.Patient + "," + RoleConstants.Admin)]
        [HttpGet("give_acces_qr")]
        public async Task<IActionResult> GiveAccessToDoctorsUsingQrCode()
        {
            string Token = await _patientService.GiveDoctorPermissionToHistoryToken();
            Token = $"{_appSettings.BaseUrl}/api/Doctor/AcceptPermissionToken/?token=" + Token;
            byte[] result = await _qrGeneratorService.GenerateQrAsync(Token);
            return File(result, "image/png");
        }
    }
}