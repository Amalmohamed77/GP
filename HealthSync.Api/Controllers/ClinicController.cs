using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Interfaces.Services;
using HealthSync.Core.DTOs.ClinicDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicController : ControllerBase
    {
        private readonly IClinicService _clinicService;
        private readonly ILogger<ClinicController> _logger;

        public ClinicController(IClinicService clinicService, ILogger<ClinicController> logger)
        {
            _clinicService = clinicService;
            _logger = logger;
        }

        // GET: api/Clinic
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClinicDetailsDto>>> GetAllClinics()
        {
            try
            {
                var clinics = await _clinicService.GetAllClinicsAsync();
                return Ok(clinics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all clinics.");
                return StatusCode(500, "Internal server error while retrieving clinics.");
            }
        }

        // GET: api/Clinic/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ClinicDetailsDto>> GetClinicById(int id)
        {
            try
            {
                var clinic = await _clinicService.GetClinicByIdAsync(id);
                return Ok(clinic);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, $"Clinic with ID {id} not found.");
                return NotFound($"Clinic with ID {id} not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving clinic with ID {id}");
                return StatusCode(500, "Internal server error while retrieving clinic.");
            }
        }

        // POST: api/Clinic
        [HttpPost]
        public async Task<ActionResult<ClinicDetailsDto>> AddClinic(ClinicCreateDto clinicDto)
        {
            try
            {
                var createdClinic = await _clinicService.AddClinicAsync(clinicDto);
                return CreatedAtAction(nameof(GetClinicById), new { id = createdClinic.Clinic_ID }, createdClinic);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new clinic.");
                return StatusCode(500, "Internal server error while adding clinic.");
            }
        }

        // PUT: api/Clinic/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateClinic(int id, ClinicUpdateDto updatedClinicDto)
        {
            try
            {
                var updatedClinic = await _clinicService.UpdateClinicAsync(id, updatedClinicDto);
                return Ok(updatedClinic);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, $"Clinic with ID {id} not found for update.");
                return NotFound($"Clinic with ID {id} not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating clinic with ID {id}");
                return StatusCode(500, "Internal server error while updating clinic.");
            }
        }

        // DELETE: api/Clinic/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteClinic(int id)
        {
            try
            {
                await _clinicService.DeleteClinicAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, $"Clinic with ID {id} not found for deletion.");
                return NotFound($"Clinic with ID {id} not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting clinic with ID {id}");
                return StatusCode(500, "Internal server error while deleting clinic.");
            }
        }
    }
}
