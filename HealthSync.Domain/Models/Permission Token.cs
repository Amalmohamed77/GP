using HealthSync.HealthSync.core.Models.Auth;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace HealthSync.Core.Models;

public class PermissionToken
{
    public  Doctor Doctor { get; set; }
    public Patient Patient { get; set; }
    public string PatientId { get; set; }
    public string DoctorId { get; set; }
    public string Token { get; set; }
    public DateTime ExpirationDate { get; set; }
    public bool IsUsed { get; set; }
    public bool IsActive { get; set; }
    
}