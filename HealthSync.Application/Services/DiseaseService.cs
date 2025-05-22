using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.DiseaseDTOs;
using HealthSync.Core.DTOs.SymptomDTOs;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using HealthSync.Core.Models.Basic;
using HealthSync.Core.Models.Relations;
using HealthSync.HealthSync.core.Models.Basic;
using Microsoft.Extensions.Logging;
 
namespace HealthSync.Application.Services
{
    public class DiseaseService : IDiseaseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DiseaseService> _logger;

        public DiseaseService(IUnitOfWork unitOfWork, ILogger<DiseaseService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ICollection<DiseaseDetailsDto>> GetAllDiseasesAsync()
        {
            try
            {
                var diseases = await _unitOfWork.Diseases.GetAllAsync(includeProperties:"Symptoms");
                var diseaseDtos = MapDiseaseToDiseaseDTo(diseases);
                return diseaseDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving all diseases.");
                throw new ApplicationException("Failed to retrieve diseases.", ex);
            }
        }

        private static ICollection<DiseaseDetailsDto> MapDiseaseToDiseaseDTo(IEnumerable<Disease> diseases)
        {
            var diseases_dto = new List<DiseaseDetailsDto>();
            foreach(var disease in diseases)
            {
                var dto_symptoms = new List<SymptomMinDetailsDto>();
                foreach ( var symptom_disease in disease.Symptoms)
                {
                    dto_symptoms.Add(CustomMapper<Symptom, SymptomMinDetailsDto>.Map(symptom_disease));
                }
                var dto = new DiseaseDetailsDto();
                dto.Symptoms = dto_symptoms;
                dto.Disease_ID = disease.Disease_ID;
                dto.DiseaseName = disease.DiseaseName;
                diseases_dto.Add(dto);
            }

            return diseases_dto;
        }
        private static DiseaseDetailsDto MapDiseaseToDiseaseDTo(Disease disease)
        {

            if (disease.Symptoms == null)
            {
                return CustomMapper<Disease, DiseaseDetailsDto>.Map(disease);
            }
            else
            {
                var dto_symptoms = new List<SymptomMinDetailsDto>();
                foreach ( var symptom_disease in disease.Symptoms)
                {
                    dto_symptoms.Add(CustomMapper<Symptom, SymptomMinDetailsDto>.Map(symptom_disease));
                }
                var dto = new DiseaseDetailsDto();
                dto.Symptoms = dto_symptoms;
                dto.Disease_ID = disease.Disease_ID;
                dto.DiseaseName = disease.DiseaseName;
                
                return dto;
            }
           
                
            

            
        }

        public async Task<DiseaseDetailsDto> GetDiseaseByIdAsync(int diseaseId)
        {
            try
            {
                var disease = await _unitOfWork.Diseases.GetByIdAsync(diseaseId);
                if (disease == null)
                {
                    _logger.LogWarning($"Disease with ID {diseaseId} not found.");
                    throw new KeyNotFoundException($"Disease with ID {diseaseId} does not exist.");
                }
                var diseaseDto = CustomMapper<Disease, DiseaseDetailsDto>.Map(disease);
                return diseaseDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving the disease with ID {diseaseId}.");
                throw new ApplicationException("Failed to retrieve the disease.", ex);
            }
        }

        public async Task<DiseaseDetailsDto> GetDiseaseByNameAsync(string diseaseName)
        {
            try
            {
                var disease = await _unitOfWork.Diseases.FindAsync(d => d.DiseaseName == diseaseName);
                if (disease == null)
                {
                    _logger.LogWarning($"Disease with ID {disease.Disease_ID} not found.");
                    throw new KeyNotFoundException($"Disease with ID {disease.Disease_ID} does not exist.");
                }
                var diseaseDto = CustomMapper<Disease, DiseaseDetailsDto>.Map(disease);
                return diseaseDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving the disease with name {diseaseName}.");
                throw new ApplicationException("Failed to retrieve the disease.", ex);
            }
        }

        public async Task<DiseaseMinDetailsDto> AddDiseaseAsync(DiseaseMinDetailsDto diseaseDto)
        {
            try
            {
                var disease = CustomMapper<DiseaseMinDetailsDto, Disease>.Map(diseaseDto);
                var createdDisease = await _unitOfWork.Diseases.CreateAsync(disease);
                await _unitOfWork.SaveChangesAsync();

                var createdDiseaseDto = CustomMapper<Disease, DiseaseMinDetailsDto>.Map(createdDisease);
                return createdDiseaseDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding the disease.");
                throw new ApplicationException("Failed to add the disease.", ex);
            }
        }

        public async Task<DiseaseMinDetailsDto> UpdateDiseaseAsync(int diseaseId, DiseaseMinDetailsDto diseaseDto)
        {
            try
            {
                var existingDisease = await _unitOfWork.Diseases.GetByIdAsync(diseaseId);
                if (existingDisease == null)
                {
                    _logger.LogWarning($"Disease with ID {diseaseId} not found.");
                    throw new KeyNotFoundException($"Disease with ID {diseaseId} does not exist.");
                }

                var updatedDisease = CustomMapper<DiseaseMinDetailsDto, Disease>.Map(diseaseDto);
                existingDisease.DiseaseName = updatedDisease.DiseaseName;

                var updated = await _unitOfWork.Diseases.UpdateAsync(existingDisease);
                await _unitOfWork.SaveChangesAsync();

                var updatedDiseaseDto = CustomMapper<Disease, DiseaseMinDetailsDto>.Map(updated);
                return updatedDiseaseDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while updating the disease with ID {diseaseId}.");
                throw new ApplicationException("Failed to update the disease.", ex);
            }
        }

        public async Task DeleteDiseaseAsync(int diseaseId)
        {
            try
            {
                await _unitOfWork.Diseases.DeleteAsync(diseaseId);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while deleting the disease with ID {diseaseId}.");
                throw new ApplicationException("Failed to delete the disease.", ex);
            }
        }
        

        public async Task<DiseaseDetailsDto> AddSymptomToDisease(int diseaseId, int symptomId)
        {
            try
            {
                var disease = await _unitOfWork.Diseases.FindAsync(d=>d.Disease_ID == diseaseId,["Symptoms"]);
                var symptom = await _unitOfWork.Symptoms.GetByIdAsync(symptomId);

                if (disease == null)
                {
                    _logger.LogWarning($"Disease with ID {diseaseId} not found.");
                    throw new KeyNotFoundException($"Disease with ID {diseaseId} does not exist.");
                }

                if (symptom == null)
                {
                    _logger.LogWarning($"Symptom with ID {symptomId} not found.");
                    throw new KeyNotFoundException($"Symptom with ID {symptomId} does not exist.");
                }

                if (disease.Symptoms.Any(ds => ds.Symptom_ID == symptomId))
                {
                    _logger.LogInformation($"Disease with ID {diseaseId} already has symptom ID {symptomId}.");
                    throw new InvalidOperationException($"Symptom already associated with disease.");
                }

                disease.Symptoms.Add(symptom);
                await _unitOfWork.SaveChangesAsync();

                
                var dto_symptoms = new List<SymptomMinDetailsDto>();
                foreach ( var symptom_disease in disease.Symptoms)
                {
                    dto_symptoms.Add(CustomMapper<Symptom, SymptomMinDetailsDto>.Map(symptom_disease));
                }
                var dto = new DiseaseDetailsDto();
                dto.Symptoms = dto_symptoms;
                dto.Disease_ID = diseaseId;
                dto.DiseaseName = disease.DiseaseName;
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while adding symptom {symptomId} to disease {diseaseId}.");
                throw new ApplicationException("Failed to add symptom to disease.", ex);
            }
        }

        public async Task<DiseaseDetailsDto> AddSymptomsToDisease(int diseaseId, List<int> symptomIds)
        {
            try
            {
                var disease = await _unitOfWork.Diseases.FindAsync(d=>d.Disease_ID == diseaseId,["Symptoms"]);
                if (disease == null)
                {
                    _logger.LogWarning($"Disease with ID {diseaseId} not found.");
                    throw new KeyNotFoundException($"Disease with ID {diseaseId} does not exist.");
                }

                // var symptoms = await _unitOfWork.Symptoms.FindAllAsync(s => symptomIds.Contains(s.Symptom_ID));

                foreach (var symptom in symptomIds)
                {
                    if (!disease.Symptoms.Any(S => S.Symptom_ID == symptom))
                    {
                        var symptom_obj = await _unitOfWork.Symptoms.GetByIdAsync(symptom);
                        disease.Symptoms.Add(symptom_obj);    
                    }
                    
                }
                // var existingSymptomIds = disease.DiseaseSymptoms.Select(ds => ds.Symptom_ID).ToList();

                // var newSymptoms = symptoms
                //     .Where(s => !existingSymptomIds.Contains(s.Symptom_ID))
                //     .Select(s => new DiseaseSymptom { Disease_ID = diseaseId, Symptom_ID = s.Symptom_ID })
                //     .ToList();

                // if (!newSymptoms.Any())
                // {
                //     _logger.LogInformation($"No new symptoms to add for disease ID {diseaseId}.");
                //     throw new InvalidOperationException("All symptoms are already associated with the disease.");
                // }
                //
                // await _unitOfWork.DiseaseSymptoms.AddRangeAsync(newSymptoms);
                await _unitOfWork.SaveChangesAsync();

                return MapDiseaseToDiseaseDTo(disease);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while adding symptoms to disease with ID {diseaseId}.");
                throw new ApplicationException("Failed to add symptoms to disease.", ex);
            }
        }


        public async Task<IEnumerable<SymptomMinDetailsDto>> GetDiseaseSymptomsById(int diseaseId)
        {
            try
            {
                var disease = await _unitOfWork.Diseases.GetByIdAsync(diseaseId);

                if (disease == null)
                {
                    _logger.LogWarning($"Disease with ID {diseaseId} not found.");
                    throw new KeyNotFoundException($"Disease with ID {diseaseId} not found.");
                }

                var symptoms = disease.DiseaseSymptoms?.Select(ds => ds.Symptom) ?? new List<Symptom>();
                return CustomMapper<IEnumerable<Symptom>,IEnumerable<SymptomMinDetailsDto>>.Map(symptoms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving symptoms for Disease ID {diseaseId}");
                throw new ApplicationException($"Failed to retrieve symptoms for Disease ID {diseaseId}.", ex);
            }
        }

        public async Task<IEnumerable<SymptomMinDetailsDto>> GetDiseaseSymptomsByName(string diseaseName)
        {
            try
            {
                var disease = await _unitOfWork.Diseases.FindAsync(
                    d => d.DiseaseName == diseaseName,
                    new[] { "DiseaseSymptoms.Symptom" }
                );

                if (disease == null)
                {
                    _logger.LogWarning($"Disease with name '{diseaseName}' not found.");
                    throw new KeyNotFoundException($"Disease with name '{diseaseName}' not found.");
                }

                var symptoms = disease.DiseaseSymptoms?.Select(ds => ds.Symptom) ?? new List<Symptom>();
                return CustomMapper<IEnumerable<Symptom>,IEnumerable<SymptomMinDetailsDto>>.Map(symptoms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving symptoms for Disease '{diseaseName}'");
                throw new ApplicationException($"Failed to retrieve symptoms for Disease '{diseaseName}'.", ex);
            }
        }

    }
}
