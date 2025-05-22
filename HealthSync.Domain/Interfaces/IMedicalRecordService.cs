using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.MedicalRecordDTOs;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.Core.Interfaces
{
    public interface IMedicalRecordService
    {
        Task<MedicalRecordDetailsDto> GetMedicalRecordByIdAsync(int medicalRecordId);
        Task<IEnumerable<MedicalRecordMinDetailsDto>> GetMedicalRecordsByCategoryAsync(string category);
        Task<IEnumerable<MedicalRecordMinDetailsDto>> GetMedicalRecordsByMedicalHistoryIdAsync(int medicalHistoryId);
        Task<MedicalRecordDetailsDto> AddMedicalRecordAsync(MedicalRecordDetailsDto medicalRecordDto);
        Task<MedicalRecordDetailsDto> UpdateMedicalRecordAsync(int medicalRecordId, MedicalRecordMinDetailsDto updatedRecordDto);
        Task DeleteMedicalRecordAsync(int medicalRecordId);
    }
}