using HealthSync.Core.DTOs;
using HealthSync.Core.DTOs.DashboardDTOS;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using HealthSync.Core.Models;
using HealthSync.Core.Models.Auth;
using HealthSync.Core.Models.Basic;
using HealthSync.Core.Models.Relations;
using HealthSync.HealthSync.core.Models.Auth;
using HealthSync.HealthSync.core.Models.Basic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthSync.InfraStructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly Lazy<IBaseRepository<Patient>> _lazyPatients;
    private readonly Lazy<IBaseRepository<Clinic>> _lazyClinics;
    private readonly Lazy<IBaseRepository<VitalSign>> _lazyVitalSigns;
    private readonly Lazy<IBaseRepository<Symptom>> _lazySymptoms;
    private readonly Lazy<IBaseRepository<DiseaseSymptom>> _lazyDiseaseSymptoms;
    private readonly Lazy<IBaseRepository<Disease>> _lazyDiseases;
    private readonly Lazy<IBaseRepository<MedicalRecord>> _lazyMedicalRecords;
    private readonly Lazy<IBaseRepository<MedicalHistory>> _lazyMedicalHistories;
    private readonly Lazy<IBaseRepository<Doctor>>  _lazyDoctors;
    private readonly Lazy<IBaseRepository<Admin>>  _lazyAdmins;
    private readonly Lazy<IBaseRepository<ClinicManager>> _lazyClinicManagers;
    private readonly Lazy<UserManager<User>> _lazyUserManager;
    private readonly Lazy<RoleManager<IdentityRole>> _lazyRoles;
    private readonly Lazy<IBaseRepository<PermissionToken>> _lazyPermissionToken;
    private readonly Lazy<IBaseRepository<PendingRequestDto>> _lazyPendingRequests;
    private readonly Lazy<IBaseRepository<RequestDetails>> _lazyRequestDetails;
    
    // private readonly Lazy<IBaseRepository<UserType>> _lazyUserTypes;
    private IDbContextTransaction _transaction;
    public IBaseRepository<Patient> Patients => _lazyPatients.Value;
    public IBaseRepository<Doctor> Doctors => _lazyDoctors.Value;
    public IBaseRepository<Admin> Admins => _lazyAdmins.Value;
    public IBaseRepository<PendingRequestDto> PendingRequests => _lazyPendingRequests.Value;
    public IBaseRepository<RequestDetails> RequestDetails => _lazyRequestDetails.Value;
    public IBaseRepository<ClinicManager> ClinicManagers => _lazyClinicManagers.Value;
    public IBaseRepository<Clinic> Clinics => _lazyClinics.Value;
    public IBaseRepository<VitalSign> VitalSigns => _lazyVitalSigns.Value;
    public IBaseRepository<Symptom> Symptoms => _lazySymptoms.Value;
    public IBaseRepository<Disease> Diseases => _lazyDiseases.Value;
    public IBaseRepository<DiseaseSymptom> DiseaseSymptoms => _lazyDiseaseSymptoms.Value;
    public IBaseRepository<MedicalRecord> MedicalRecords => _lazyMedicalRecords.Value;
    public IBaseRepository<MedicalHistory> MedicalHistories => _lazyMedicalHistories.Value;
    public UserManager<User> UserManager => _lazyUserManager.Value;
    public RoleManager<IdentityRole> RoleManager => _lazyRoles.Value;
    public IBaseRepository<PermissionToken> PermissionToken => _lazyPermissionToken.Value;
    public IBaseRepository<UserType> UserTypes => throw new NotImplementedException();

    public UnitOfWork
    (
        ApplicationDbContext context,
        // Lazy<IBaseRepository<UserType>> lazyUserTypes,
        Lazy<IBaseRepository<Patient>> lazyPatients,
        Lazy<IBaseRepository<Doctor>> lazyDoctors,
        Lazy<IBaseRepository<Admin>> lazyAdmins,
        Lazy<IBaseRepository<Clinic>> LazyClinics,
        Lazy<IBaseRepository<ClinicManager>> LazyClinicManagers,
        Lazy<IBaseRepository<VitalSign>> LazyVitalSigns,
        Lazy<IBaseRepository<Symptom>> LazySymptoms,
        Lazy<IBaseRepository<Disease>> LazyDiseases,
        Lazy<IBaseRepository<DiseaseSymptom>> LazyDiseaseSymptoms,
        Lazy<IBaseRepository<MedicalRecord>> LazyMedicalRecords,
        Lazy<IBaseRepository<MedicalHistory>> LazyMedicalHistories,
        Lazy<UserManager<User>> lazyUserManager,
        Lazy<RoleManager<IdentityRole>> lazyRoles, Lazy<IBaseRepository<PermissionToken>> lazyPermissionToken,
        Lazy<IBaseRepository<PendingRequestDto>> lazyPendingRequests,
        Lazy<IBaseRepository<RequestDetails>> lazyRequestDetails)
    {
        _context = context;

        // Initialize Lazy repositories
        _lazyClinics = LazyClinics;
        _lazyClinicManagers = LazyClinicManagers;
        _lazyVitalSigns = LazyVitalSigns;
        _lazySymptoms = LazySymptoms;
        _lazyDiseases = LazyDiseases;
        _lazyDiseaseSymptoms = LazyDiseaseSymptoms;
        _lazyMedicalRecords = LazyMedicalRecords;
        _lazyMedicalHistories = LazyMedicalHistories;
        _lazyPatients = lazyPatients;
        _lazyDoctors = lazyDoctors;
        _lazyAdmins = lazyAdmins;
        _lazyUserManager = lazyUserManager;
        _lazyRoles = lazyRoles;
        _lazyPermissionToken = lazyPermissionToken;
        _lazyPendingRequests = lazyPendingRequests;
        _lazyRequestDetails = lazyRequestDetails;
        // _lazyUserTypes = lazyUserTypes;
    }

    
    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

  
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task CommitAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
        }
    }

    public async void Dispose()
    {
        await _context.DisposeAsync();
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
        }
    }
}