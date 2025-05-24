using HealthSync.Core.DTOs.ClinicDTOs;
using HealthSync.Core.DTOs.DoctorDTOs;

namespace HealthSync.Core.DTOs.DashboardDTOS;

public class RequestDetails:PendingRequestDto
{
    public List<DoctorDetailsDto> DoctorDetails {get;set;}
    public List<ClinicDetailsDto> ClinicDetails {get;set;}
}