using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.DiseaseDTOs;
using HealthSync.Core.DTOs.SymptomDTOs;
using HealthSync.Core.Models.Basic;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.Core.Interfaces.Services
{
    public interface IDiseaseService
    {
        Task<ICollection<DiseaseDetailsDto>> GetAllDiseasesAsync();
        Task<DiseaseDetailsDto> GetDiseaseByIdAsync(int diseaseId);
        Task<DiseaseDetailsDto> GetDiseaseByNameAsync(string diseaseName);
        Task<DiseaseMinDetailsDto> AddDiseaseAsync(DiseaseMinDetailsDto diseaseDto);
        Task<DiseaseMinDetailsDto> UpdateDiseaseAsync(int diseaseId, DiseaseMinDetailsDto diseaseDto);
        Task DeleteDiseaseAsync(int diseaseId);
        Task<DiseaseDetailsDto> AddSymptomToDisease(int diseaseId, int symptomId);
        Task<DiseaseDetailsDto> AddSymptomsToDisease(int diseaseId, List<int> symptomIds);
        Task<IEnumerable<SymptomMinDetailsDto>> GetDiseaseSymptomsById(int diseaseId);
        Task<IEnumerable<SymptomMinDetailsDto>> GetDiseaseSymptomsByName(string diseaseName);
        //TODO Remains Add Medicine to Disease
    }
}