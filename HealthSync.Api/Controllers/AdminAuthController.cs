using HealthSync.Application.Services;
using HealthSync.core.Abstractions.Application.Interfaces;
using HealthSync.Core.consts;
using HealthSync.Core.DTOs.AuthDTOs;
using Microsoft.AspNetCore.Mvc;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminAuthController:ControllerBase
    {
        private readonly IAuthService _authService;
        public AdminAuthController(IAuthService authService)
        {
            _authService = authService;
        }
        
        [HttpPost("register_profile")]
        public async Task<IActionResult> RegisterAsync([FromBody] AdminRegisterModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _authService.RegisterProfileAsync(model,UserTypesEnum.Admin.Name);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }
    }
}