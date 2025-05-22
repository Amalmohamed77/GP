using System.Collections.Generic;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.MedicalHistoryDTOs;
using HealthSync.Core.DTOs.MedicalRecordDTOs;

namespace HealthSync.Core.Interfaces
{
    public interface IMedicalHistoryService
    {
        Task<MedicalHistoryDetailsDto> GetMedicalHistoryByIdAsync(int medicalHistoryId);
        Task<MedicalHistoryDetailsDto> GetMedicalHistoryByPatientIdAsync(int patientId);
        Task<MedicalHistoryDetailsDto> AddMedicalHistoryAsync(int patientId);
        Task DeleteMedicalHistoryAsync(int medicalHistoryId);
        Task<MedicalRecordMinDetailsDto> AddMedicalRecordToMedicalHistory(int medicalHistoryId, MedicalRecordMinDetailsDto medicalRecordDto);
    }
}

        // Task<MedicalHistory> UpdateMedicalHistoryAsync(int medicalHistoryId, MedicalHistory updatedHistory);