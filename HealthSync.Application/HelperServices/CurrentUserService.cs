using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace EduStream.Application.HelperServices;

public class CurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated => _httpContextAccessor.HttpContext.User?.Identity?.IsAuthenticated ?? false;
    public string UserId => _httpContextAccessor.HttpContext.User?.FindFirst("uid").Value;
    public string email => _httpContextAccessor.HttpContext.User?.FindFirst(ClaimTypes.Email)?.Value;
    public string role => _httpContextAccessor.HttpContext.User?.FindFirst(ClaimTypes.Role).Value;
    public string expirationDate => _httpContextAccessor.HttpContext.User?.FindFirst("exp")?.Value;
    public string username =>  _httpContextAccessor.HttpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
}