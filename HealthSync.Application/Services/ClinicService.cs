using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.ClinicDTOs;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using HealthSync.HealthSync.core.Models.Basic;
using Microsoft.Extensions.Logging;

namespace HealthSync.Application.Services
{
    public class ClinicService : IClinicService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ClinicService> _logger;

        public ClinicService(IUnitOfWork unitOfWork, ILogger<ClinicService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<ClinicDetailsDto>> GetAllClinicsAsync()
        {
            try
            {
                var clinics = await _unitOfWork.Clinics.GetAllAsync();
                return clinics.Select(c => new ClinicDetailsDto
                {
                    Clinic_ID = c.Clinic_ID,
                    Name = c.Name,
                    Address = c.Address,
                    ContactNumber = c.ContactNumber,
                    ContactEmail = c.ContactEmail,
                    ServicesOffered = c.ServicesOffered,
                    OperatingHours = c.OperatingHours
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all clinics");
                throw new ApplicationException("An error occurred while fetching clinics.", ex);
            }
        }

        public async Task<ClinicDetailsDto> GetClinicByIdAsync(int clinicId)
        {
            try
            {
                var clinic = await _unitOfWork.Clinics.GetByIdAsync(clinicId);
                if (clinic == null)
                {
                    _logger.LogWarning($"Clinic with ID {clinicId} not found.");
                    throw new KeyNotFoundException($"Clinic with ID {clinicId} does not exist.");
                }
                return new ClinicDetailsDto
                {
                    Clinic_ID = clinic.Clinic_ID,
                    Name = clinic.Name,
                    Address = clinic.Address,
                    ContactNumber = clinic.ContactNumber,
                    ContactEmail = clinic.ContactEmail,
                    ServicesOffered = clinic.ServicesOffered,
                    OperatingHours = clinic.OperatingHours
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving clinic with ID {clinicId}");
                throw;
            }
        }

        public async Task<ClinicDetailsDto> AddClinicAsync(ClinicCreateDto clinicDto)
        {
            try
            {
                var clinic = new Clinic
                {
                    Name = clinicDto.Name,
                    Address = clinicDto.Address,
                    ContactNumber = clinicDto.ContactNumber,
                    ContactEmail = clinicDto.ContactEmail,
                    ServicesOffered = clinicDto.ServicesOffered,
                    OperatingHours = clinicDto.OperatingHours,
                    Status = (int)RequestsType.Pending,
                    Organization_ID =1
                };
                var createdClinic = await _unitOfWork.Clinics.CreateAsync(clinic);
                await _unitOfWork.SaveChangesAsync();
                return new ClinicDetailsDto
                {
                    Clinic_ID = createdClinic.Clinic_ID,
                    Name = createdClinic.Name,
                    Address = createdClinic.Address,
                    ContactNumber = createdClinic.ContactNumber,
                    ContactEmail = createdClinic.ContactEmail,
                    ServicesOffered = createdClinic.ServicesOffered,
                    OperatingHours = createdClinic.OperatingHours
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding clinic");
                throw new ApplicationException("An error occurred while adding a clinic.", ex);
            }
        }

        public async Task<ClinicDetailsDto> UpdateClinicAsync(int clinicId, ClinicUpdateDto updatedClinicDto)
        {
            try
            {
                var clinic = await _unitOfWork.Clinics.GetByIdAsync(clinicId);
                if (clinic == null)
                {
                    _logger.LogWarning($"Clinic with ID {clinicId} not found.");
                    throw new KeyNotFoundException($"Clinic with ID {clinicId} does not exist.");
                }

                clinic.Name = updatedClinicDto.Name;
                clinic.Address = updatedClinicDto.Address;
                clinic.ContactNumber = updatedClinicDto.ContactNumber;
                clinic.ContactEmail = updatedClinicDto.ContactEmail;
                clinic.ServicesOffered = updatedClinicDto.ServicesOffered;
                clinic.OperatingHours = updatedClinicDto.OperatingHours;

                var updated = await _unitOfWork.Clinics.UpdateAsync(clinic);
                await _unitOfWork.SaveChangesAsync();
                return new ClinicDetailsDto
                {
                    Clinic_ID = updated.Clinic_ID,
                    Name = updated.Name,
                    Address = updated.Address,
                    ContactNumber = updated.ContactNumber,
                    ContactEmail = updated.ContactEmail,
                    ServicesOffered = updated.ServicesOffered,
                    OperatingHours = updated.OperatingHours
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating clinic with ID {clinicId}");
                throw;
            }
        }

        public async Task DeleteClinicAsync(int clinicId)
        {
            try
            {
                var clinic = await _unitOfWork.Clinics.GetByIdAsync(clinicId);
                if (clinic == null)
                {
                    _logger.LogWarning($"Clinic with ID {clinicId} not found.");
                    throw new KeyNotFoundException($"Clinic with ID {clinicId} does not exist.");
                }

                await _unitOfWork.Clinics.DeleteAsync(clinicId);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting clinic with ID {clinicId}");
                throw;
            }
        }
    }
}
