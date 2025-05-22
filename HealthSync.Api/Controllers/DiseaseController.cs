using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.DiseaseDTOs;
using HealthSync.Core.DTOs.SymptomDTOs;
using HealthSync.Core.Interfaces.Services;
using HealthSync.Core.Models.Basic;
using HealthSync.HealthSync.core.Models.Basic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
  
namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiseaseController : ControllerBase
    {
        private readonly IDiseaseService _diseaseService;
        private readonly ILogger<DiseaseController> _logger;

        public DiseaseController(IDiseaseService diseaseService, ILogger<DiseaseController> logger)
        {
            _diseaseService = diseaseService;
            _logger = logger;
        }

        // GET: api/Disease
        [HttpGet]
        public async Task<ActionResult<ICollection<DiseaseDetailsDto>>> GetAllDiseases()
        {
            try
            {
                var diseases = await _diseaseService.GetAllDiseasesAsync();
                return Ok(diseases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all diseases.");
                return StatusCode(500, "Internal server error while retrieving diseases.");
            }
        }

        // GET: api/Disease/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<DiseaseDetailsDto>> GetDiseaseById(int id)
        {
            try
            {
                var disease = await _diseaseService.GetDiseaseByIdAsync(id);
                return disease == null ? NotFound($"Disease with ID {id} not found.") : Ok(disease);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving disease with ID {id}");
                return StatusCode(500, "Internal server error while retrieving disease.");
            }
        }

        // GET: api/Disease/name/{diseaseName}
        [HttpGet("name/{diseaseName}")]
        public async Task<ActionResult<DiseaseDetailsDto>> GetDiseaseByName(string diseaseName)
        {
            try
            {
                var disease = await _diseaseService.GetDiseaseByNameAsync(diseaseName);
                return disease == null ? NotFound($"Disease '{diseaseName}' not found.") : Ok(disease);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving disease '{diseaseName}'");
                return StatusCode(500, "Internal server error while retrieving disease.");
            }
        }

        // POST: api/Disease
        [HttpPost]
        public async Task<ActionResult<DiseaseMinDetailsDto>> AddDisease(DiseaseMinDetailsDto disease)
        {
            try
            {
                var createdDisease = await _diseaseService.AddDiseaseAsync(disease);
                return StatusCode(StatusCodes.Status201Created, createdDisease);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new disease.");
                return StatusCode(500, "Internal server error while adding disease.");
            }
        }

        // PUT: api/Disease/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<DiseaseMinDetailsDto>> UpdateDisease(int id, DiseaseMinDetailsDto updatedDisease)
        {
            try
            {
                var result = await _diseaseService.UpdateDiseaseAsync(id, updatedDisease);
                return result == null ? NotFound($"Disease with ID {id} not found.") : NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating disease with ID {id}");
                return StatusCode(500, "Internal server error while updating disease.");
            }
        }

        // DELETE: api/Disease/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDisease(int id)
        {
            try
            {
                await _diseaseService.DeleteDiseaseAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting disease with ID {id}");
                return StatusCode(500, "Internal server error while deleting disease.");
            }
        }

        // POST: api/Disease/{diseaseId}/add-symptom/{symptomId}
        [HttpPost("{diseaseId}/add-symptom/{symptomId}")]
        public async Task<ActionResult<DiseaseDetailsDto>> AddSymptomToDisease(int diseaseId, int symptomId)
        {
            try
            {
                var res = await _diseaseService.AddSymptomToDisease(diseaseId, symptomId);
                return Ok(res);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Symptom or Disease not found.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding symptom to disease.");
                return StatusCode(500, "Internal server error while adding symptom.");
            }
        }

        // POST: api/Disease/{diseaseId}/add-symptoms
        [HttpPost("{diseaseId}/add-symptoms")]
        public async Task<ActionResult<DiseaseDetailsDto>> AddSymptomsToDisease(int diseaseId, [FromBody] List<int> symptomIds)
        {
            try
            {
                var diseaseDto_obj = await _diseaseService.AddSymptomsToDisease(diseaseId, symptomIds);
                return StatusCode(StatusCodes.Status202Accepted,diseaseDto_obj);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "One or more symptoms or disease not found.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding multiple symptoms to disease.");
                return StatusCode(500, "Internal server error while adding symptoms.");
            }
        }

        // GET: api/Disease/{id}/symptoms
        [HttpGet("{id}/symptoms")]
        public async Task<ActionResult<IEnumerable<SymptomMinDetailsDto>>> GetDiseaseSymptomsById(int id)
        {
            try
            {
                var symptoms = await _diseaseService.GetDiseaseSymptomsById(id);
                return Ok(symptoms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving symptoms for Disease ID {id}");
                return StatusCode(500, "Internal server error while retrieving symptoms.");
            }
        }

        // GET: api/Disease/name/{diseaseName}/symptoms
        [HttpGet("name/{diseaseName}/symptoms")]
        public async Task<ActionResult<IEnumerable<SymptomMinDetailsDto>>> GetDiseaseSymptomsByName(string diseaseName)
        {
            try
            {
                var symptoms = await _diseaseService.GetDiseaseSymptomsByName(diseaseName);
                return Ok(symptoms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving symptoms for Disease '{diseaseName}'");
                return StatusCode(500, "Internal server error while retrieving symptoms.");
            }
        }
    }
}
