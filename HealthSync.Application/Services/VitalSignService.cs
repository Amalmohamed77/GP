using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.VitalSignDTOs;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using HealthSync.HealthSync.core.Models.Basic;
using Microsoft.Extensions.Logging;

namespace HealthSync.Application.Services
{
    public class VitalSignService : IVitalSignService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<VitalSignService> _logger;

        public VitalSignService(IUnitOfWork unitOfWork, ILogger<VitalSignService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<VitalSignDetailsDto>> GetVitalSignsByPatientIdAsync(string patientId)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (patient == null)
                {
                    _logger.LogWarning($"Patient with ID {patientId} not found.");
                    throw new KeyNotFoundException($"Patient with ID {patientId} not found.");
                }

                var vitalSigns = await _unitOfWork.VitalSigns.FindAllAsync(v => v.Patient_ID == patientId);
                return vitalSigns.Select(vs => CustomMapper<VitalSign, VitalSignDetailsDto>.Map(vs));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching vital signs for patient {patientId}");
                throw;
            }
        }

        public async Task<VitalSignDetailsDto> GetVitalSignByIdAsync(int vitalSignId)
        {
            try
            {
                var vitalSign = await _unitOfWork.VitalSigns.GetByIdAsync(vitalSignId);
                if (vitalSign == null)
                {
                    _logger.LogWarning($"Vital sign with ID {vitalSignId} not found.");
                    throw new KeyNotFoundException($"Vital sign with ID {vitalSignId} not found.");
                }
                return CustomMapper<VitalSign, VitalSignDetailsDto>.Map(vitalSign);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching vital sign {vitalSignId}");
                throw;
            }
        }

        public async Task<IEnumerable<VitalSignDetailsDto>> GetBloodPressureReadsAsync(string patientId)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (patient == null)
                {
                    _logger.LogWarning($"Patient with ID {patientId} not found.");
                    throw new KeyNotFoundException($"Patient with ID {patientId} not found.");
                }

                var vitalSigns = await _unitOfWork.VitalSigns.FindAllAsync(vs => vs.Patient_ID == patientId && vs.Type == "BloodPressure");
                
                return vitalSigns.Select(vs => CustomMapper<VitalSign, VitalSignDetailsDto>.Map(vs));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching vital signs of type Blood Pressure for patient {patientId}");
                throw;
            }
        }
        public async Task<IEnumerable<VitalSignDetailsDto>> GetBloodSugareReadsAsync(string patientId)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (patient == null)
                {
                    _logger.LogWarning($"Patient with ID {patientId} not found.");
                    throw new KeyNotFoundException($"Patient with ID {patientId} not found.");
                }

                var vitalSigns = await _unitOfWork.VitalSigns.FindAllAsync(vs => vs.Patient_ID == patientId && vs.Type == "BloodSugar");
                
                return vitalSigns.Select(vs => CustomMapper<VitalSign, VitalSignDetailsDto>.Map(vs));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching vital signs of type Blood Sugar for patient {patientId}");
                throw;
            }
        }
        public async Task<IEnumerable<VitalSignDetailsDto>> GetHeartRateReadsAsync(string patientId)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (patient == null)
                {
                    _logger.LogWarning($"Patient with ID {patientId} not found.");
                    throw new KeyNotFoundException($"Patient with ID {patientId} not found.");
                }

                var vitalSigns = await _unitOfWork.VitalSigns.FindAllAsync(vs => vs.Patient_ID == patientId && vs.Type == "HeartRate");
                
                return vitalSigns.Select(vs => CustomMapper<VitalSign, VitalSignDetailsDto>.Map(vs));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching vital signs of type Heart Rate for patient {patientId}");
                throw;
            }
        }

        public async Task<VitalSignDetailsDto> AddVitalSignAsync(VitalSignCreateDto vitalSignDto, string patientId)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (patient == null)
                {
                    _logger.LogWarning($"Patient with ID {patientId} not found.");
                    throw new KeyNotFoundException($"Patient with ID {patientId} not found.");
                }

                var vitalSign = CustomMapper<VitalSignCreateDto, VitalSign>.Map(vitalSignDto);
                vitalSign.Patient_ID = patientId;

                var createdVitalSign = await _unitOfWork.VitalSigns.CreateAsync(vitalSign);
                await _unitOfWork.SaveChangesAsync();
                return CustomMapper<VitalSign, VitalSignDetailsDto>.Map(createdVitalSign);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error adding vital sign for patient {patientId}");
                throw;
            }
        }

        public async Task<VitalSignDetailsDto> UpdateVitalSignAsync(int vitalSignId, VitalSignCreateDto vitalSignDto)
        {
            try
            {
                var existingVitalSign = await _unitOfWork.VitalSigns.GetByIdAsync(vitalSignId);
                if (existingVitalSign == null)
                {
                    _logger.LogWarning($"Vital sign with ID {vitalSignId} not found.");
                    throw new KeyNotFoundException($"Vital sign with ID {vitalSignId} not found.");
                }

                var updatedVitalSign = CustomMapper<VitalSignCreateDto, VitalSign>.Map(vitalSignDto);
                existingVitalSign.Type = updatedVitalSign.Type;
                existingVitalSign.Reads = updatedVitalSign.Reads;
                existingVitalSign.DateTime = updatedVitalSign.DateTime;

                var updated = await _unitOfWork.VitalSigns.UpdateAsync(existingVitalSign);
                await _unitOfWork.SaveChangesAsync();
                return CustomMapper<VitalSign, VitalSignDetailsDto>.Map(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating vital sign {vitalSignId}");
                throw;
            }
        }

        public async Task DeleteVitalSignAsync(int vitalSignId)
        {
            try
            {
                var vitalSign = await _unitOfWork.VitalSigns.GetByIdAsync(vitalSignId);
                if (vitalSign == null)
                {
                    _logger.LogWarning($"Vital sign with ID {vitalSignId} not found.");
                    throw new KeyNotFoundException($"Vital sign with ID {vitalSignId} not found.");
                }

                await _unitOfWork.VitalSigns.DeleteAsync(vitalSignId);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting vital sign {vitalSignId}");
                throw;
            }
        }
    }
}
