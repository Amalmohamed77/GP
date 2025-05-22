using HealthSync.Core.DTOs.AuthDTOs;
using HealthSync.Core.Models.Auth;
using HealthSync.HealthSync.core.Models.Auth;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;

namespace HealthSync.core.Abstractions.Application.Interfaces
{
    public interface IAuthService
    { 
        Task<AuthModel> RegisterProfileAsync(RegisterProfileModel model, string usertype);
        Task<AuthModel> RegisterUserAsync(RegisterModel model);

        Task<UserAuthModel> CreateBaseUser(RegisterModel model, bool pending);
        // Task<UserAuthModel> CreateBaseUser(RegisterModel model,UserTypesEnum type, bool pending);


        Task<JwtSecurityToken> CreateJwtToken(User user, string? sessionId);
        Task<AuthModel> RefreshTokenAsync(string token);
        Task<bool> RevokeTokenAsync(string token);

        Task<AuthModel> UnifyTokenCreation(User user);
        Task<AuthModel> GetTokenAsync(TokenRequestModel model);
        Task<string> AddRoleAsync(AddRoleModel model);
        Task<ConfirmEmailDTO> SendConfirmationEmail(string email);
        Task<ConfirmEmailDTO> ConfirmEmail(string email, string code);
        Task<PasswordResetResponse> ChangePassword(string email, PasswordChangeDTO passwordResetDTO);
        Task<PasswordResetResponse> RequestPasswordResetLink(string email);
        Task<PasswordResetResponse> ResetPasswordAsync(PasswordResetDTO model);
        Task<AuthModel> RegisterClinicManagerAsync(ClinicManagerRegisterModel model);

    }
}