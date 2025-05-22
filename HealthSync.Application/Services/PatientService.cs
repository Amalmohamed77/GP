using System.Security.Cryptography;
using EduStream.Application.HelperServices;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Models;

namespace HealthSync.Application.Services;

public class PatientService : IPatientService
{
    private readonly IBaseRepository<PermissionToken> _permissionTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly CurrentUserService _currentUserService;

    public PatientService(
        CurrentUserService currentUserService, IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _permissionTokenRepository = _unitOfWork.PermissionToken;
        _currentUserService = currentUserService;
    }

    public async Task<string> GiveDoctorPermissionToHistoryToken()
    {
        var permissionToken = new PermissionToken
        {
            PatientId = _currentUserService.UserId,
            Token = generateToken(),
            ExpirationDate = DateTime.UtcNow.AddDays(7)
        };
        await _permissionTokenRepository.CreateAsync(permissionToken);
        await _unitOfWork.SaveChangesAsync();
        return permissionToken.Token;
    }

    public async Task<bool> AcceptPermissionTokenToHistoryAsDoctor(string token)
    {
        var tokenrecord = await _permissionTokenRepository.FindAsync(t => t.Token == token);
        if (!string.IsNullOrEmpty(tokenrecord.DoctorId))
        {
            return false;
        }

        tokenrecord.DoctorId = _currentUserService.UserId;
        tokenrecord.IsUsed = true;
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static string generateToken()
    {
        var randomNumber = new byte[32];
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
        }

        return Convert.ToBase64String(randomNumber);
    }
}

public interface IPatientService
{
    public Task<string> GiveDoctorPermissionToHistoryToken();
    public Task<bool> AcceptPermissionTokenToHistoryAsDoctor(string token);
}