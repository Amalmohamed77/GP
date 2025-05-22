using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.VitalSignDTOs;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VitalSignController : ControllerBase
    {
        private readonly IVitalSignService _vitalSignService;
        private readonly ILogger<VitalSignController> _logger;

        public VitalSignController(IVitalSignService vitalSignService, ILogger<VitalSignController> logger)
        {
            _vitalSignService = vitalSignService;
            _logger = logger;
        }

        // [HttpGet("patient/{patientId}")]
        // public async Task<ActionResult<IEnumerable<VitalSignDetailsDto>>> GetVitalSignsByPatientId(string patientId)
        // {
        //     try
        //     {
        //         return Ok(await _vitalSignService.GetVitalSignsByPatientIdAsync(patientId));
        //     }
        //     catch (KeyNotFoundException ex)
        //     {
        //         _logger.LogWarning(ex.Message);
        //         return NotFound(ex.Message);
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Unexpected error occurred.");
        //         return StatusCode(500, "An error occurred while processing your request.");
        //     }
        // }

        // [HttpGet("{id}")]
        // public async Task<ActionResult<VitalSignDetailsDto>> GetVitalSignById(int id)
        // {
        //     try
        //     {
        //         return Ok(await _vitalSignService.GetVitalSignByIdAsync(id));
        //     }
        //     catch (KeyNotFoundException ex)
        //     {
        //         _logger.LogWarning(ex.Message);
        //         return NotFound(ex.Message);
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Unexpected error occurred.");
        //         return StatusCode(500, "An error occurred while processing your request.");
        //     }
        // }

        [HttpGet("patient/{patientId}/blood-pressure")]
        public async Task<ActionResult<IEnumerable<VitalSignDetailsDto>>> GetBloodPressureReads(string patientId)
        {
            try
            {
                var result = await _vitalSignService.GetBloodPressureReadsAsync(patientId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex.Message);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching blood pressure readings.");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet("patient/{patientId}/blood-sugar")]
        public async Task<ActionResult<IEnumerable<VitalSignDetailsDto>>> GetBloodSugarReads(string patientId)
        {
            try
            {
                var result = await _vitalSignService.GetBloodSugareReadsAsync(patientId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex.Message);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching blood sugar readings.");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet("patient/{patientId}/heart-rate")]
        public async Task<ActionResult<IEnumerable<VitalSignDetailsDto>>> GetHeartRateReads(string patientId)
        {
            try
            {
                var result = await _vitalSignService.GetHeartRateReadsAsync(patientId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex.Message);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching heart rate readings.");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPost("patient/{patientId}")]
        public async Task<ActionResult<VitalSignDetailsDto>> AddVitalSign([FromBody] VitalSignCreateDto vitalSignDto, [FromQuery] string patientId)
        {
            try
            {
                var createdVitalSign = await _vitalSignService.AddVitalSignAsync(vitalSignDto, patientId);
                return Ok(createdVitalSign);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex.Message);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred.");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        // [HttpPut("{id}")]
        // public async Task<ActionResult> UpdateVitalSign(int id, [FromBody] VitalSignCreateDto vitalSignDto)
        // {
        //     try
        //     {
        //         await _vitalSignService.UpdateVitalSignAsync(id, vitalSignDto);
        //         return NoContent();
        //     }
        //     catch (KeyNotFoundException ex)
        //     {
        //         _logger.LogWarning(ex.Message);
        //         return NotFound(ex.Message);
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Unexpected error occurred.");
        //         return StatusCode(500, "An error occurred while processing your request.");
        //     }
        // }

        // [HttpDelete("{id}")]
        // public async Task<ActionResult> DeleteVitalSign(int id)
        // {
        //     try
        //     {
        //         await _vitalSignService.DeleteVitalSignAsync(id);
        //         return NoContent();
        //     }
        //     catch (KeyNotFoundException ex)
        //     {
        //         _logger.LogWarning(ex.Message);
        //         return NotFound(ex.Message);
        //     }
        // }
    }
}
