using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.MedicalHistoryDTOs;
using HealthSync.Core.DTOs.MedicalRecordDTOs;
using HealthSync.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalHistoryController : ControllerBase
    {
        private readonly IMedicalHistoryService _medicalHistoryService;

        public MedicalHistoryController(IMedicalHistoryService medicalHistoryService)
        {
            _medicalHistoryService = medicalHistoryService;
        }

        // GET: api/MedicalHistory/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MedicalHistoryDetailsDto>> GetMedicalHistoryById(int id)
        {
            try
            {
                var history = await _medicalHistoryService.GetMedicalHistoryByIdAsync(id);
                if (history == null)
                    return NotFound($"Medical history with ID {id} not found.");

                return Ok(history);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/MedicalHistory/patient/{patientId}
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<MedicalHistoryDetailsDto>> GetMedicalHistoryByPatientId(int patientId)
        {
            try
            {
                var history = await _medicalHistoryService.GetMedicalHistoryByPatientIdAsync(patientId);
                if (history == null)
                    return NotFound($"No medical history found for patient ID {patientId}.");

                return Ok(history);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/MedicalHistory
        [HttpPost]
        public async Task<ActionResult<MedicalHistoryDetailsDto>> AddMedicalHistory(int patientId)
        {
            try
            {
                var createdHistory = await _medicalHistoryService.AddMedicalHistoryAsync(patientId);
                return CreatedAtAction(nameof(GetMedicalHistoryById), new { id = createdHistory.MedicalHistory_ID }, createdHistory);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/MedicalHistory/{medicalHistoryId}/medical-records
        [HttpPost("{medicalHistoryId}/medical-records")]
        public async Task<ActionResult<MedicalRecordMinDetailsDto>> AddMedicalRecordToMedicalHistory(int medicalHistoryId, MedicalRecordMinDetailsDto medicalRecordDto)
        {
            try
            {
                var createdRecord = await _medicalHistoryService.AddMedicalRecordToMedicalHistory(medicalHistoryId, medicalRecordDto);
                if (createdRecord == null)
                {
                    return NotFound($"Medical History with ID {medicalHistoryId} not found.");
                }

                return CreatedAtAction(nameof(GetMedicalHistoryById), new { id = medicalHistoryId }, createdRecord);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/MedicalHistory/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMedicalHistory(int id)
        {
            try
            {
                await _medicalHistoryService.DeleteMedicalHistoryAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
