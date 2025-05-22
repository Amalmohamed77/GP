using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.SymptomDTOs;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.Core.Interfaces.Services
{
    public interface ISymptomService
    {
        Task<IEnumerable<SymptomDetailsDto>> GetAllSymptomsAsync();
        Task<SymptomDetailsDto> GetSymptomByIdAsync(int symptomId);
        Task<SymptomMinDetailsDto> AddSymptomAsync(SymptomMinDetailsDto symptomDto);
        Task<SymptomMinDetailsDto> UpdateSymptomAsync(int symptomId, SymptomMinDetailsDto symptomDto);
        Task DeleteSymptomAsync(int symptomId);
    }
}