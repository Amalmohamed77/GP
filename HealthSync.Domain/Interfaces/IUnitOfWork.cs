using HealthSync.Core.DTOs;
using HealthSync.Core.DTOs.DashboardDTOS;
using HealthSync.Core.Interfaces.Services;
using HealthSync.Core.Models;
using HealthSync.Core.Models.Auth;
using HealthSync.Core.Models.Basic;
using HealthSync.Core.Models.Relations;
using HealthSync.HealthSync.core.Models.Auth;
using HealthSync.HealthSync.core.Models.Basic;
using Microsoft.AspNetCore.Identity;

namespace HealthSync.Core.Interfaces;

public interface IUnitOfWork:IDisposable
{
    IBaseRepository<Patient> Patients { get;}
    IBaseRepository<ClinicManager> ClinicManagers { get;}
    IBaseRepository<Clinic> Clinics { get; }
    IBaseRepository<Symptom> Symptoms { get; }
    IBaseRepository<DiseaseSymptom> DiseaseSymptoms { get; }
    IBaseRepository<Disease> Diseases { get; }
    IBaseRepository<VitalSign> VitalSigns { get; }
    IBaseRepository<PermissionToken> PermissionToken { get; }
    IBaseRepository<MedicalRecord> MedicalRecords { get; }
    IBaseRepository<MedicalHistory> MedicalHistories { get; }
    IBaseRepository<Doctor> Doctors { get; }
    UserManager<User> UserManager { get; }
    IBaseRepository<Admin> Admins { get; }
    IBaseRepository<PendingRequestDto> PendingRequests { get; }
    IBaseRepository<RequestDetails> RequestDetails { get; }
    RoleManager<IdentityRole> RoleManager { get; }
    // IBaseRepository<UserType> UserTypes { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task CommitAsync();
    Task RollbackAsync();
    Task BeginTransactionAsync();
}