using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.SymptomDTOs;
using HealthSync.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SymptomController : ControllerBase
    {
        private readonly ISymptomService _symptomService;
        private readonly ILogger<SymptomController> _logger;

        public SymptomController(ISymptomService symptomService, ILogger<SymptomController> logger)
        {
            _symptomService = symptomService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SymptomDetailsDto>>> GetAllSymptoms()
        {
            try
            {
                var symptoms = await _symptomService.GetAllSymptomsAsync();
                return Ok(symptoms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving all symptoms.");
                return StatusCode(500, "An internal server error occurred. Please try again later.");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SymptomDetailsDto>> GetSymptomById(int id)
        {
            try
            {
                var symptom = await _symptomService.GetSymptomByIdAsync(id);
                return symptom == null ? NotFound($"Symptom with ID {id} not found.") : Ok(symptom);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving symptom with ID {id}.");
                return StatusCode(500, "An internal server error occurred. Please try again later.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<SymptomMinDetailsDto>> AddSymptom(SymptomMinDetailsDto symptomDto)
        {
            try
            {
                var createdSymptom = await _symptomService.AddSymptomAsync(symptomDto);
                return CreatedAtAction(nameof(GetSymptomById), new { id = createdSymptom.Symptom_ID }, createdSymptom);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding a new symptom.");
                return StatusCode(500, "An internal server error occurred. Please try again later.");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateSymptom(int id, SymptomMinDetailsDto symptomDto)
        {
            try
            {
                var updated = await _symptomService.UpdateSymptomAsync(id, symptomDto);
                return updated == null ? NotFound($"Symptom with ID {id} not found.") : NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while updating symptom with ID {id}.");
                return StatusCode(500, "An internal server error occurred. Please try again later.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSymptom(int id)
        {
            try
            {
                await _symptomService.DeleteSymptomAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while deleting symptom with ID {id}.");
                return StatusCode(500, "An internal server error occurred. Please try again later.");
            }
        }
    }
}