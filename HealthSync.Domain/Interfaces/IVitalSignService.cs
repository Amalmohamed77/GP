using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.VitalSignDTOs;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.Core.Interfaces
{
    public interface IVitalSignService
    {
        Task<IEnumerable<VitalSignDetailsDto>> GetVitalSignsByPatientIdAsync(string patientId);
        Task<VitalSignDetailsDto> GetVitalSignByIdAsync(int vitalSignId);
        Task<IEnumerable<VitalSignDetailsDto>> GetBloodPressureReadsAsync(string patientId);
        Task<IEnumerable<VitalSignDetailsDto>> GetBloodSugareReadsAsync(string patientId);
        Task<IEnumerable<VitalSignDetailsDto>> GetHeartRateReadsAsync(string patientId);
        Task<VitalSignDetailsDto> AddVitalSignAsync(VitalSignCreateDto vitalSignDto, string patientId);
        Task<VitalSignDetailsDto> UpdateVitalSignAsync(int vitalSignId, VitalSignCreateDto vitalSignDto);
        Task DeleteVitalSignAsync(int vitalSignId);
    }
}