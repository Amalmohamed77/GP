using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using HealthSync.Core.DTOs.MedicalRecordDTOs;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces;
using HealthSync.HealthSync.core.Models.Basic;
using Microsoft.Extensions.Logging;

namespace HealthSync.Application.Services
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MedicalRecordService> _logger;

        public MedicalRecordService(IUnitOfWork unitOfWork, ILogger<MedicalRecordService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<MedicalRecordDetailsDto> GetMedicalRecordByIdAsync(int medicalRecordId)
        {
            try
            {
                var record = await _unitOfWork.MedicalRecords.GetByIdAsync(medicalRecordId);
                if (record == null)
                {
                    _logger.LogWarning($"Medical Record with ID {medicalRecordId} not found.");
                    throw new KeyNotFoundException($"Medical Record with ID {medicalRecordId} does not exist.");
                }

                return CustomMapper<MedicalRecord,MedicalRecordDetailsDto>.Map(record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving Medical Record with ID {medicalRecordId}");
                throw new ApplicationException($"Failed to retrieve Medical Record with ID {medicalRecordId}.", ex);
            }
        }

        public async Task<IEnumerable<MedicalRecordMinDetailsDto>> GetMedicalRecordsByCategoryAsync(string category)
        {
            try
            {
                var records = await _unitOfWork.MedicalRecords.FindAllAsync(m => m.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
                return CustomMapper<IEnumerable<MedicalRecord>,IEnumerable<MedicalRecordMinDetailsDto>>.Map(records);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving Medical Records by Category '{category}'");
                throw new ApplicationException($"Failed to retrieve Medical Records by Category '{category}'.", ex);
            }
        }

        public async Task<IEnumerable<MedicalRecordMinDetailsDto>> GetMedicalRecordsByMedicalHistoryIdAsync(int medicalHistoryId)
        {
            try
            {
                var records = await _unitOfWork.MedicalRecords.FindAllAsync(m => m.MedicalHistory_ID == medicalHistoryId);
                return CustomMapper<IEnumerable<MedicalRecord>,IEnumerable<MedicalRecordMinDetailsDto>>.Map(records);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving Medical Records for Medical History ID {medicalHistoryId}");
                throw new ApplicationException($"Failed to retrieve Medical Records for Medical History ID {medicalHistoryId}.", ex);
            }
        }

        public async Task<MedicalRecordDetailsDto> AddMedicalRecordAsync(MedicalRecordDetailsDto medicalRecordDto)
        {
            try
            {
                var medicalRecord = CustomMapper<MedicalRecordDetailsDto,MedicalRecord>.Map(medicalRecordDto);
                var createdRecord = await _unitOfWork.MedicalRecords.CreateAsync(medicalRecord);
                await _unitOfWork.SaveChangesAsync();

                return CustomMapper<MedicalRecord,MedicalRecordDetailsDto>.Map(createdRecord);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding Medical Record.");
                throw new ApplicationException("Failed to add Medical Record.", ex);
            }
        }

        public async Task<MedicalRecordDetailsDto> UpdateMedicalRecordAsync(int medicalRecordId, MedicalRecordMinDetailsDto updatedRecordDto)
        {
            try
            {
                var existingRecord = await _unitOfWork.MedicalRecords.GetByIdAsync(medicalRecordId);
                if (existingRecord == null)
                {
                    _logger.LogWarning($"Medical Record with ID {medicalRecordId} not found.");
                    throw new KeyNotFoundException($"Medical Record with ID {medicalRecordId} does not exist.");
                }

                existingRecord = CustomMapper<MedicalRecordMinDetailsDto, MedicalRecord>.Map(updatedRecordDto);
                var updated = await _unitOfWork.MedicalRecords.UpdateAsync(existingRecord);
                await _unitOfWork.SaveChangesAsync();

                return CustomMapper<MedicalRecord,MedicalRecordDetailsDto>.Map(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating Medical Record with ID {medicalRecordId}");
                throw new ApplicationException($"Failed to update Medical Record with ID {medicalRecordId}.", ex);
            }
        }

        public async Task DeleteMedicalRecordAsync(int medicalRecordId)
        {
            try
            {
                await _unitOfWork.MedicalRecords.DeleteAsync(medicalRecordId);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting Medical Record with ID {medicalRecordId}");
                throw new ApplicationException($"Failed to delete Medical Record with ID {medicalRecordId}.", ex);
            }
        }
    }
}
