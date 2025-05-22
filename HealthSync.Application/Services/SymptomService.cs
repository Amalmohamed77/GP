using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.SymptomDTOs;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using HealthSync.HealthSync.core.Models.Basic;
using Microsoft.Extensions.Logging;

namespace HealthSync.Application.Services
{
    public class SymptomService : ISymptomService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SymptomService> _logger;

        public SymptomService(IUnitOfWork unitOfWork, ILogger<SymptomService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<SymptomDetailsDto>> GetAllSymptomsAsync()
        {
            try
            {
                var symptoms = await _unitOfWork.Symptoms.GetAllAsync();
                var symptomDtos = symptoms.Select(s => CustomMapper<Symptom, SymptomDetailsDto>.Map(s));
                return symptomDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving all symptoms.");
                throw;
            }
        }

        public async Task<SymptomDetailsDto> GetSymptomByIdAsync(int symptomId)
        {
            try
            {
                if (symptomId <= 0)
                {
                    _logger.LogWarning("Invalid symptomId provided: {SymptomId}", symptomId);
                    throw new ArgumentException("Symptom ID must be a positive integer.", nameof(symptomId));
                }

                var symptom = await _unitOfWork.Symptoms.GetByIdAsync(symptomId);
                if (symptom == null)
                {
                    _logger.LogInformation("Symptom with ID {SymptomId} not found.", symptomId);
                    return null;
                }

                var symptomDto = CustomMapper<Symptom, SymptomDetailsDto>.Map(symptom);
                return symptomDto;
            }
            catch (ArgumentException argEx)
            {
                _logger.LogWarning(argEx, "Invalid argument provided to GetSymptomByIdAsync.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving the symptom with ID {SymptomId}.", symptomId);
                throw;
            }
        }

        public async Task<SymptomMinDetailsDto> AddSymptomAsync(SymptomMinDetailsDto symptomDto)
        {
            try
            {
                if (symptomDto == null)
                {
                    _logger.LogWarning("Null symptomDto provided to AddSymptomAsync.");
                    throw new ArgumentNullException(nameof(symptomDto), "Symptom DTO cannot be null.");
                }

                var symptom = CustomMapper<SymptomMinDetailsDto, Symptom>.Map(symptomDto);
                var createdSymptom = await _unitOfWork.Symptoms.CreateAsync(symptom);
                await _unitOfWork.SaveChangesAsync();

                var createdSymptomDto = CustomMapper<Symptom, SymptomMinDetailsDto>.Map(createdSymptom);
                return createdSymptomDto;
            }
            catch (ArgumentNullException argNullEx)
            {
                _logger.LogWarning(argNullEx, "Invalid argument provided to AddSymptomAsync.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding a new symptom.");
                throw;
            }
        }

        public async Task<SymptomMinDetailsDto> UpdateSymptomAsync(int symptomId, SymptomMinDetailsDto symptomDto)
        {
            try
            {
                if (symptomDto == null)
                {
                    _logger.LogWarning("Null symptomDto provided to UpdateSymptomAsync.");
                    throw new ArgumentNullException(nameof(symptomDto), "Symptom DTO cannot be null.");
                }

                if (symptomId <= 0)
                {
                    _logger.LogWarning("Invalid symptomId provided: {SymptomId}", symptomId);
                    throw new ArgumentException("Symptom ID must be a positive integer.", nameof(symptomId));
                }

                var existingSymptom = await _unitOfWork.Symptoms.GetByIdAsync(symptomId);
                if (existingSymptom == null)
                {
                    _logger.LogInformation("Symptom with ID {SymptomId} not found for update.", symptomId);
                    return null;
                }

                var updatedSymptom = CustomMapper<SymptomMinDetailsDto, Symptom>.Map(symptomDto);
                existingSymptom.Type = updatedSymptom.Type;
                existingSymptom.Level = updatedSymptom.Level;

                var updated = await _unitOfWork.Symptoms.UpdateAsync(existingSymptom);
                await _unitOfWork.SaveChangesAsync();

                var updatedSymptomDto = CustomMapper<Symptom, SymptomMinDetailsDto>.Map(updated);
                return updatedSymptomDto;
            }
            catch (ArgumentNullException argNullEx)
            {
                _logger.LogWarning(argNullEx, "Invalid argument provided to UpdateSymptomAsync.");
                throw;
            }
            catch (ArgumentException argEx)
            {
                _logger.LogWarning(argEx, "Invalid argument provided to UpdateSymptomAsync.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the symptom with ID {SymptomId}.", symptomId);
                throw;
            }
        }

        public async Task DeleteSymptomAsync(int symptomId)
        {
            try
            {
                if (symptomId <= 0)
                {
                    _logger.LogWarning("Invalid symptomId provided: {SymptomId}", symptomId);
                    throw new ArgumentException("Symptom ID must be a positive integer.", nameof(symptomId));
                }

                await _unitOfWork.Symptoms.DeleteAsync(symptomId);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (ArgumentException argEx)
            {
                _logger.LogWarning(argEx, "Invalid argument provided to DeleteSymptomAsync.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the symptom with ID {SymptomId}.", symptomId);
                throw;
            }
        }
    }
}