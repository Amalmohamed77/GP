using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.MedicalHistoryDTOs;
using HealthSync.Core.DTOs.MedicalRecordDTOs;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Helpers;
using HealthSync.Core.Models.Basic;
using Microsoft.Extensions.Logging;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.Application.Services
{
    public class MedicalHistoryService : IMedicalHistoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MedicalHistoryService> _logger;

        public MedicalHistoryService(IUnitOfWork unitOfWork, ILogger<MedicalHistoryService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<MedicalHistoryDetailsDto> GetMedicalHistoryByIdAsync(int medicalHistoryId)
        {
            try
            {
                var medicalHistory = await _unitOfWork.MedicalHistories.GetByIdAsync(medicalHistoryId);
                if (medicalHistory == null) return null;

                return CustomMapper<MedicalHistory, MedicalHistoryDetailsDto>.Map(medicalHistory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving Medical History with ID {medicalHistoryId}");
                throw new ApplicationException($"Failed to retrieve Medical History with ID {medicalHistoryId}.", ex);
            }
        }

        public async Task<MedicalHistoryDetailsDto> GetMedicalHistoryByPatientIdAsync(int patientId)
        {
            try
            {
                var medicalHistory = await _unitOfWork.MedicalHistories.FindAsync(h => h.Patient_ID == patientId);
                if (medicalHistory == null) return null;

                return CustomMapper<MedicalHistory, MedicalHistoryDetailsDto>.Map(medicalHistory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving Medical History for Patient ID {patientId}");
                throw new ApplicationException($"Failed to retrieve Medical History for Patient ID {patientId}.", ex);
            }
        }

        public async Task<MedicalHistoryDetailsDto> AddMedicalHistoryAsync(int patientId)
        {
            try
            {
                var medicalHistory = new MedicalHistory
                {
                    Patient_ID = patientId,
                    MedicalRecords = new List<MedicalRecord>()
                };

                var createdHistory = await _unitOfWork.MedicalHistories.CreateAsync(medicalHistory);
                await _unitOfWork.SaveChangesAsync();

                return CustomMapper<MedicalHistory, MedicalHistoryDetailsDto>.Map(createdHistory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding Medical History.");
                throw new ApplicationException("Failed to add Medical History.", ex);
            }
        }

        public async Task<MedicalRecordMinDetailsDto> AddMedicalRecordToMedicalHistory(int medicalHistoryId, MedicalRecordMinDetailsDto medicalRecordDto)
        {
            try
            {
                var medicalHistory = await _unitOfWork.MedicalHistories.GetByIdAsync(medicalHistoryId);
                if (medicalHistory == null)
                {
                    _logger.LogError($"Medical History with ID {medicalHistoryId} not found.");
                    throw new KeyNotFoundException($"Medical History with ID {medicalHistoryId} does not exist.");
                }

                var medicalRecord = CustomMapper<MedicalRecordMinDetailsDto, MedicalRecord>.Map(medicalRecordDto);

                await _unitOfWork.MedicalRecords.CreateAsync(medicalRecord);
                await _unitOfWork.SaveChangesAsync();

                return CustomMapper< MedicalRecord, MedicalRecordMinDetailsDto>.Map(medicalRecord);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error adding Medical Record to Medical History with ID {medicalHistoryId}");
                throw new ApplicationException($"Failed to add Medical Record to Medical History with ID {medicalHistoryId}.", ex);
            }
        }

        public async Task DeleteMedicalHistoryAsync(int medicalHistoryId)
        {
            try
            {
                var medicalHistory = await _unitOfWork.MedicalHistories.GetByIdAsync(medicalHistoryId);
                if (medicalHistory == null)
                {
                    _logger.LogError($"Medical History with ID {medicalHistoryId} not found.");
                    throw new KeyNotFoundException($"Medical History with ID {medicalHistoryId} does not exist.");
                }

                await _unitOfWork.MedicalHistories.DeleteAsync(medicalHistoryId);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting Medical History with ID {medicalHistoryId}");
                throw new ApplicationException($"Failed to delete Medical History with ID {medicalHistoryId}.", ex);
            }
        }
    }
}
