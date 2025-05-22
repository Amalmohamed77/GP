using System.Data.SqlTypes;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HealthSync.core.Abstractions.Application.Interfaces;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using HealthSync.Core.DTOs.AuthDTOs;
using HealthSync.Core.Models.Auth;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using HealthSync.Core.Helpers;
using HealthSync.HealthSync.core.Models.Auth;
using HealthSync.Core.consts;
using System.Text.Encodings.Web;
using Microsoft.EntityFrameworkCore;
using System.Web;
using Hangfire;
using EduStream.Application.HelperServices;
using Org.BouncyCastle.Crypto.Generators;
using System.Data;

namespace HealthSync.Services.Implementations.AuthServices
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly JWT _jwt;
        private readonly ILogger<AuthService> _logger;
        
        private readonly UrlEncoder _urlEncoder;

        // private readonly IEmailService _emailService;
        private readonly string _confirmEmailEndpoint;
        private readonly string _passwordResetEndpoint;
        private readonly CurrentUserService _currentUserService;
        
        public AuthService(
            IOptions<JWT> jwt,
            ILogger<AuthService> logger,
            UrlEncoder urlencoder,
            IOptions<AppSettings> appsettings,
            IUnitOfWork unitOfWork, CurrentUserService currentUserService)
        {
            _jwt = jwt.Value;
            _logger = logger;
            _urlEncoder = urlencoder;
            // _emailService = emailService;
            _confirmEmailEndpoint = $"{appsettings.Value.BaseUrl}/api/Auth/confirmemail";
            _passwordResetEndpoint = $"{appsettings.Value.BaseUrl}/api/Auth/reset-password";
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }


        public async Task<AuthModel> RegisterProfileAsync(RegisterProfileModel model, string usertype)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return new AuthModel { Message = "You must login to create profile",IsAuthenticated = false};
            }

            var user = await _unitOfWork.UserManager.FindByIdAsync(_currentUserService.UserId);
            await _unitOfWork.UserManager.AddToRoleAsync(user, usertype);
            try
            {
                if (usertype.Equals(RoleConstants.Patient) && model is PatientRegisterModel patientRegisterModel)
                {
                    var patient= new Patient { UserInformation = user,Category=patientRegisterModel.Category };
                    await _unitOfWork.Patients.CreateAsync(patient);
                }
                else if (usertype.Equals(RoleConstants.Doctor) && model is DoctorRegisterModel doctorRegisterModel)
                {
                    var doctorinfo = new Doctor { UserInformation = user, Specialization = doctorRegisterModel.Specialization, YearsOfExp = doctorRegisterModel.YearsOfExperience};
                    await _unitOfWork.Doctors.CreateAsync(doctorinfo);
                }else if (usertype.Equals(RoleConstants.Admin) && model is AdminRegisterModel adminRegisterModel)
                {
                    var admin = new Admin { User_Information = user, AccessLevel = adminRegisterModel.AccessLevel };
                    await _unitOfWork.Admins.CreateAsync(admin);
                }
                // else if (usertype.Equals(RoleConstants.ClinicManager) && model is ClinicManagerRegisterModel registerModel)
                // {
                //     var clinicManager = new ClinicManager { User_Information= user, AccessLevel = registerModel.};
                //     await _unitOfWork.ClinicManagers.CreateAsync(clinicManager);
                // }

                await _unitOfWork.SaveChangesAsync();
                return await UnifyTokenCreation(user);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error happend while registering Profile \n {@ex}",ex);
                return new AuthModel { Message = "Error happend while registering Profile" };
            }
        }

        public async Task<AuthModel> RegisterUserAsync(RegisterModel model)
        {
            UserAuthModel result =  await CreateBaseUser(model);
            if (result.IsValid == false)
            {
                return new AuthModel { Message = result.Message };
            }

            User user = result.User;
            await SendConfirmationEmail(user.Email);
            return await UnifyTokenCreation(user);
        }

        public async Task<AuthModel> GetTokenAsync(TokenRequestModel model)
        {
            try
            {
                var user = await _unitOfWork.UserManager.FindByEmailAsync(model.Email);

                if (user is null || !await _unitOfWork.UserManager.CheckPasswordAsync(user, model.Password))
                {
                    await Task.Delay(1000);
                    return new AuthModel { Message = "Invalid Credentials" };
                }

                var authModel = await UnifyTokenCreation(user);

                await _unitOfWork.SaveChangesAsync();
                return authModel;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while generating the token.");
                return new AuthModel
                    { Message = $"An error occurred while generating the token. Please try again later.{ex}" };
            }
        }

        // public Task<UserAuthModel> CreateBaseUser(RegisterModel model, UserTypesEnum type, bool pending)
        // {
        //     throw new NotImplementedException();
        // }

        public async Task<JwtSecurityToken> CreateJwtToken(User user, string? sessionId = null)
        {
            try
            {
                var roles = await _unitOfWork.UserManager.GetRolesAsync(user);
                var roleClaims = new List<Claim>();
                
                foreach (var role in roles)
                    roleClaims.Add(new Claim("roles", role));
                if (string.IsNullOrEmpty(sessionId))
                {
                    sessionId = Guid.NewGuid().ToString();
                }

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim("uid", user.Id.ToString()),
                    new Claim("session_id", sessionId),
                }.Union(roleClaims);

                var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes((string)_jwt.SigningKey));
                var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha512);

                var jwtSecurityToken = new JwtSecurityToken(
                    issuer: _jwt.Issuer,
                    audience: _jwt.Audience,
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(_jwt.DurationInMinutes),
                    signingCredentials: signingCredentials);

                return jwtSecurityToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating the JWT token.");
                throw; // Re-throwing since this method does not return an AuthModel
            }
        }

        public async Task<UserAuthModel> CreateBaseUser(RegisterModel model, bool pending = false)
        {
            try
            {
                if (await _unitOfWork.UserManager.FindByEmailAsync(model.Email) is not null)
                {
                    return new UserAuthModel { IsValid = false, Message = "Email is already Used" };
                }
        
                if (await _unitOfWork.UserManager.FindByNameAsync(model.Username) is not null)
                {
                    return new UserAuthModel { IsValid = false, Message = "UserName is already Used" };
                }
                
                var user = CustomMapper<RegisterModel, User>.Map(model);
                user.Id = Guid.NewGuid().ToString();
                if (pending)
                {
                    user.Pending = true;
                }
        
                var result = await _unitOfWork.UserManager.CreateAsync(user, model.Password);
                await _unitOfWork.SaveChangesAsync();
                if (!result.Succeeded)
                {
                    var errors = string.Empty;
                    foreach (var error in result.Errors)
                        errors += $"{error.Description},";
        
                    return new UserAuthModel { IsValid = false, Message = errors };
                }
                
                await _unitOfWork.SaveChangesAsync();
                return new UserAuthModel
                {
                    User = user,
                    IsValid = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating the base user.");
                return new UserAuthModel
                {
                    IsValid = false, Message = $"An error occurred while creating the user. Please try again later.{ex}"
                };
            }
        }

        public async Task<AuthModel> UnifyTokenCreation(User user)
        {
            try
            {
                var jwtSecurityToken = await CreateJwtToken(user);
                var token = new RefreshToken();
                if (user.RefreshTokens.Any(t => t.IsActive))
                {
                    token = user.RefreshTokens.FirstOrDefault(t => t.IsActive);
                } //change this later to check the client of the user and session
                else
                {
                    token = GenerateRefreshToken();
                }

                user.RefreshTokens.Add(token);
                await _unitOfWork.UserManager.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return new AuthModel
                {
                    Email = user.Email,
                    ExpiresOn = jwtSecurityToken.ValidTo,
                    IsAuthenticated = true,
                    Roles = jwtSecurityToken.Claims.Where(c => c.Type == "roles").Select(c => c.Value).ToList(),
                    AccessToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                    Username = user.UserName,
                    RefreshToken = token.Token,
                    RefreshTokenExpiration = token.ExpiresOn,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating the unified token.");
                throw new Exception(
                    $"An error occurred while generating the token. Please try again later.{ex.Message}");
            }
        }


        private RefreshToken GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }

            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                ExpiresOn = DateTime.UtcNow.AddDays(10),
                CreatedOn = DateTime.UtcNow
            };
        }

        public async Task<AuthModel> RefreshTokenAsync(string token)
        {
            var authModel = new AuthModel();

            var user = await _unitOfWork.UserManager.Users.SingleOrDefaultAsync(u =>
                u.RefreshTokens.Any(t => t.Token == token));

            if (user == null)
            {
                authModel.Message = "Invalid Token";
                return authModel;
            }

            var refreshToken = user.RefreshTokens.Single(t => t.Token == token);
            if (!refreshToken.IsActive)
            {
                authModel.Message = "InActive token";
                return authModel;
            }

            refreshToken.RevokedOn = DateTime.UtcNow;

            authModel = await UnifyTokenCreation(user);

            return authModel;
        }

        public async Task<bool> RevokeTokenAsync(string token)
        {
            var user = await _unitOfWork.UserManager.Users.SingleOrDefaultAsync(u =>
                u.RefreshTokens.Any(t => t.Token == token));

            if (user == null)
                return false;

            var refreshToken = user.RefreshTokens.Single(t => t.Token == token);

            if (!refreshToken.IsActive)
                return false;

            refreshToken.RevokedOn = DateTime.UtcNow;

            await _unitOfWork.UserManager.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }


        private async Task<string> GenerateEmailConfirmationTokenAsync(string email)
        {
            try
            {
                var user = await _unitOfWork.UserManager.FindByEmailAsync(email);
                if (user == null)
                {
                    throw new InvalidOperationException("User not found");
                }

                return await _unitOfWork.UserManager.GenerateEmailConfirmationTokenAsync(user);
            }
            catch (Exception ex)
            {
                return $"error happend while generating Confirmation Token{ex}";
            }
        }

        private Task SendConfirmationEmailAsync(string email, string code)
        {
            var callbackUrl = new UriBuilder(_confirmEmailEndpoint);
            var query = HttpUtility.ParseQueryString(callbackUrl.Query);
            query["email"] = _urlEncoder.Encode(email);
            query["code"] = _urlEncoder.Encode(code);
            callbackUrl.Query = query.ToString();
            string subject = "Confirm your email";
            string htmlmessage =
                $"Please confirm your account by <a href='{callbackUrl.ToString()}'>clicking here</a>.";
            BackgroundJob.Enqueue<IEmailService>(es => es.SendMailAsync(email, subject, htmlmessage));
            return Task.CompletedTask;
        }

        public async Task<ConfirmEmailDTO> ConfirmEmail(string email, string code)
        {
            try
            {
                var user = await _unitOfWork.UserManager.FindByEmailAsync(email);
                if (user == null)
                {
                    return new ConfirmEmailDTO { Message = "Error confirming your email." };
                }

                var result = await _unitOfWork.UserManager.ConfirmEmailAsync(user, code);
                if (result.Succeeded)
                {
                    await _unitOfWork.SaveChangesAsync();
                    return new ConfirmEmailDTO { Message = "Thank you for confirming your email.", IsConfirmed = true };
                }


                return new ConfirmEmailDTO { Message = $"Error confirming your email." };
            }
            catch (Exception ex)
            {
                _logger.LogError("exception happend", ex);
                return new ConfirmEmailDTO { Message = "Error confirming your email." };
            }
        }

        public async Task<ConfirmEmailDTO> SendConfirmationEmail(string email)
        {
            try
            {
                var token = await GenerateEmailConfirmationTokenAsync(email);
                await SendConfirmationEmailAsync(email, token);
                return new ConfirmEmailDTO { Message = "Email Sent Successfuly", IsConfirmed = true };
            }
            catch (Exception ex)
            {
                return new ConfirmEmailDTO
                    { Message = "Error Happend while sending Confirmation Email", IsConfirmed = false };
            }
        }

        public async Task<PasswordResetResponse> ChangePassword(string email, PasswordChangeDTO passwordResetDTO)
        {
            var passwordResetResponse = new PasswordResetResponse();
            var user = await _unitOfWork.UserManager.FindByEmailAsync(email);
            if (user is null || !await _unitOfWork.UserManager.CheckPasswordAsync(user, passwordResetDTO.OldPassword))
            {
                passwordResetResponse.Message = "Invalid Password";
            }

            var result = await _unitOfWork.UserManager.ChangePasswordAsync(user, passwordResetDTO.OldPassword,
                passwordResetDTO.NewPassword);
            if (!result.Succeeded)
            {
                var errorMessages = string.Join((string?)", ", (IEnumerable<string?>)result.Errors.Select(e => e.Description));
                passwordResetResponse.Message = $"{errorMessages}";
            }

            passwordResetResponse.IsReseted = true;
            passwordResetResponse.Message = "Password Changed Successfuly";
            return passwordResetResponse;
        }

        public async Task<PasswordResetResponse> RequestPasswordResetLink(string email)
        {
            var passwordResponse = new PasswordResetResponse();
            var user = await _unitOfWork.UserManager.FindByEmailAsync(email);
            if (user is null)
            {
                passwordResponse.Message = "User with this email does not exist.";
            }

            var token = await _unitOfWork.UserManager.GeneratePasswordResetTokenAsync(user);
            await SendResetPasswordEmail(user.Email, token);
            passwordResponse.IsReseted = true;
            passwordResponse.Message = $"Password Reset Link has been sent successfuly,Check your inbox!";
            return passwordResponse;
        }

        private async Task SendResetPasswordEmail(string email, string resetLink)
        {
            var callbackUrl =
                new UriBuilder(_passwordResetEndpoint); //TODO:Change redirect Url To the FrontEnd EndPoint
            var query = HttpUtility.ParseQueryString(callbackUrl.Query);
            query["email"] = _urlEncoder.Encode(email);
            query["resetLink"] = _urlEncoder.Encode(resetLink);
            callbackUrl.Query = query.ToString();

            string subject = "Reset Your Password";
            string htmlmessage = $"Please reset your password by clicking <a href='{callbackUrl.ToString()}'>here</a>.";
            BackgroundJob.Enqueue<IEmailService>(es => es.SendMailAsync(email, subject, htmlmessage));
        }

        public async Task<PasswordResetResponse> ResetPasswordAsync(PasswordResetDTO model)
        {
            var response = new PasswordResetResponse();
            var user = await _unitOfWork.UserManager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                response.Message = "User with this email does not exist.";
                return response;
            }

            var result = await _unitOfWork.UserManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            await _unitOfWork.SaveChangesAsync();
            if (!result.Succeeded)
            {
                var errorMessages = string.Join((string?)", ", (IEnumerable<string?>)result.Errors.Select(e => e.Description));
                response.Message = $"Error while reseting password: {errorMessages}";
                return response;
            }

            response.Message = "Password reset successfuly";
            response.IsReseted = true;
            return response;
        }

        public async Task<string> AddRoleAsync(AddRoleModel model)
        {
            var user = await _unitOfWork.UserManager.FindByIdAsync(model.user_id);

            if (user is null || !await _unitOfWork.RoleManager.RoleExistsAsync(model.Role))
                return "Invalid user ID or Role";

            if (await _unitOfWork.UserManager.IsInRoleAsync(user, model.Role))
                return "User already assigned to this role";

            var result = await _unitOfWork.UserManager.AddToRoleAsync(user, model.Role);
            await _unitOfWork.SaveChangesAsync();
            return result.Succeeded ? string.Empty : "Sonething went wrong";
        }


        public async Task<AuthModel> RegisterClinicManagerAsync(ClinicManagerRegisterModel model)
        {
            try
            {
                // Create Base User
                var registerModel = new RegisterModel
                {
                    Email = model.Email,
                    Password = model.Password,
                    PhoneNumber = model.PhoneNumber,
                    Username = model.Username,
                    First_Name = model.First_Name,
                    Last_Name = model.Last_Name
                };

                var baseUser = await CreateBaseUser(registerModel, pending: false);

                if (baseUser == null || baseUser.User == null)
                    return new AuthModel { Message = "Failed to create base user", IsAuthenticated = false };

                // Add Role
                await _unitOfWork.UserManager.AddToRoleAsync(baseUser.User, RoleConstants.ClinicManager);


                // Create ClinicManager
                var clinicManager = new ClinicManager
                {
                    Manager_ID = baseUser.User.Id,
                    AccessLevel = model.AccessLevel
                };

                await _unitOfWork.ClinicManagers.CreateAsync(clinicManager);
                await _unitOfWork.SaveChangesAsync(default);

                // Generate token
                return await UnifyTokenCreation(baseUser.User);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during ClinicManager registration.");
                return new AuthModel { Message = "An error occurred", IsAuthenticated = false };
            }
        }

    }
}
