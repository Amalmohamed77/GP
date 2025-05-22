// AuthController.cs
using HealthSync.Core.consts;
using HealthSync.Core.DTOs.AuthDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Web;
using HealthSync.Core.Interfaces;
using HealthSync.core.Abstractions.Application.Interfaces;

namespace HealthSync.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterModel model) //registers base user
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _authService.RegisterUserAsync(model);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);
            if (!string.IsNullOrEmpty(result.RefreshToken) && !string.IsNullOrEmpty(result.AccessToken))
            {
                SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
            }

            return Ok(result);
        }

        [HttpPost("signin")]
        public async Task<IActionResult> SignInAsync([FromBody] TokenRequestModel model)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }

            var result = await _authService.GetTokenAsync(model);

            if (!result.IsAuthenticated)
            {
                return BadRequest(result.Message);
            }
            if (!string.IsNullOrEmpty(result.RefreshToken) && !string.IsNullOrEmpty(result.AccessToken))
            {
                SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
            }
            return Ok(result);
        }

        [HttpGet("refreshToken")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];

            var result = await _authService.RefreshTokenAsync(refreshToken);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            if (!string.IsNullOrEmpty(result.RefreshToken) && !string.IsNullOrEmpty(result.AccessToken))
            {
                SetAccessTokenInCookie(result.AccessToken, result.ExpiresOn);
                SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
            }

            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> RevokeToken(RevokeToken model)
        {
            var token = model.Token ?? Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(token))
                return BadRequest("Token is required!");

            var result = await _authService.RevokeTokenAsync(token);

            if (!result)
                return BadRequest("Token is invalid!");
            Response.Cookies.Delete("refreshToken");
            Response.Cookies.Delete("accessToken");
            return Ok();
        }

        [HttpGet("confirmemail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string email, [FromQuery] string code)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(code)) return BadRequest("Error confirming your email. Email or code is missing.");
            var result = await _authService.ConfirmEmail(email, Uri.UnescapeDataString(code));
            if (!result.IsConfirmed)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpPost("ResendEmail")]
        public async Task<IActionResult> SendConfirmationEmail([FromBody] SendConfirmationMailDTO emailDTO)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            try
            {
                var result = await _authService.SendConfirmationEmail(emailDTO.email);
                if (!result.IsConfirmed) { return BadRequest(result.Message); }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest("Error While resending Email");
            }
        }

        [Authorize()]
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody] PasswordChangeDTO chanagePasswordDTO)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var result = await _authService.ChangePassword(userEmail, chanagePasswordDTO);
            if (!result.IsReseted) { return BadRequest(new { errors = result.Message }); }
            return Ok(result);
        }

        [HttpPost("resetpassword")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetDTO model)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }

            model.Email = HttpUtility.UrlDecode(model.Email);
            model.Email = Uri.UnescapeDataString(model.Email);

            model.Token = HttpUtility.UrlDecode(model.Token);
            model.Token = Uri.UnescapeDataString(model.Token);

            var result = await _authService.ResetPasswordAsync(model);
            if (!result.IsReseted) { return BadRequest(result.Message); }

            return Ok(result);
        }

        [HttpPost("resetpasswordrequest")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] SendConfirmationMailDTO model)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            var result = await _authService.RequestPasswordResetLink(model.email);
            if (!result.IsReseted) { return BadRequest(result.Message); }
            return Ok(result.Message);
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpPost("addRole")]
        public async Task<IActionResult> AddRoleAsync([FromBody] AddRoleModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.AddRoleAsync(model);

            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);

            return Ok(model);
        }

        private void SetRefreshTokenInCookie(string refreshToken, DateTime expires)
        {
            var RefreshTokencookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = expires.ToLocalTime(),
                Secure = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            };
            Response.Cookies.Append("refreshToken", refreshToken, RefreshTokencookieOptions);
        }
        private void SetAccessTokenInCookie(string accessToken, DateTime expires)
        {
            var AccessTokenCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = expires.ToLocalTime(),
                Secure = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            };
            Response.Cookies.Append("accessToken", accessToken, AccessTokenCookieOptions);
        }

        [HttpPost("register-clinic-manager")]
        public async Task<IActionResult> RegisterClinicManager([FromBody] ClinicManagerRegisterModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterClinicManagerAsync(model);

            if (!result.IsAuthenticated)
                return BadRequest(result);

            return Ok(result);
        }

    }
}
