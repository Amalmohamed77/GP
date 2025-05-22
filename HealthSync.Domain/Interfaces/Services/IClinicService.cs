using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.ClinicDTOs;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.Core.Interfaces.Services
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDetailsDto>> GetAllClinicsAsync();
        Task<ClinicDetailsDto> GetClinicByIdAsync(int clinicId);
        Task<ClinicDetailsDto> AddClinicAsync(ClinicCreateDto clinicDto);
        Task<ClinicDetailsDto> UpdateClinicAsync(int clinicId, ClinicUpdateDto updatedClinicDto);
        Task DeleteClinicAsync(int clinicId);
    }
}