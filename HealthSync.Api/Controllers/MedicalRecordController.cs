using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.MedicalRecordDTOs;
using HealthSync.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalRecordController : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecordService;

        public MedicalRecordController(IMedicalRecordService medicalRecordService)
        {
            _medicalRecordService = medicalRecordService;
        }

        // GET: api/MedicalRecord/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MedicalRecordDetailsDto>> GetMedicalRecordById(int id)
        {
            try
            {
                var record = await _medicalRecordService.GetMedicalRecordByIdAsync(id);
                if (record == null) return NotFound($"Medical record with ID {id} not found.");

                return Ok(record);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error while retrieving medical record with ID {id}: {ex.Message}");
            }
        }

        // GET: api/MedicalRecord/category/{category}
        [HttpGet("category/{category}")]
        public async Task<ActionResult<IEnumerable<MedicalRecordMinDetailsDto>>> GetMedicalRecordsByCategory(string category)
        {
            try
            {
                var records = await _medicalRecordService.GetMedicalRecordsByCategoryAsync(category);
                if (records == null || !records.Any())
                    return NotFound($"No medical records found in category '{category}'.");

                return Ok(records);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error while retrieving medical records in category '{category}': {ex.Message}");
            }
        }

        // GET: api/MedicalRecord/history/{medicalHistoryId}
        [HttpGet("history/{medicalHistoryId}")]
        public async Task<ActionResult<IEnumerable<MedicalRecordMinDetailsDto>>> GetMedicalRecordsByMedicalHistoryId(int medicalHistoryId)
        {
            try
            {
                var records = await _medicalRecordService.GetMedicalRecordsByMedicalHistoryIdAsync(medicalHistoryId);
                if (records == null || !records.Any())
                    return NotFound($"No medical records found for medical history ID {medicalHistoryId}.");

                return Ok(records);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error while retrieving medical records for medical history ID {medicalHistoryId}: {ex.Message}");
            }
        }

        // POST: api/MedicalRecord
        [HttpPost]
        public async Task<ActionResult<MedicalRecordDetailsDto>> AddMedicalRecord(MedicalRecordDetailsDto medicalRecordDto)
        {
            try
            {
                var createdRecord = await _medicalRecordService.AddMedicalRecordAsync(medicalRecordDto);
                return CreatedAtAction(nameof(GetMedicalRecordById), new { id = createdRecord.MedicalRecord_ID }, createdRecord);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error while creating medical record: {ex.Message}");
            }
        }

        // PUT: api/MedicalRecord/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateMedicalRecord(int id, MedicalRecordMinDetailsDto updatedRecordDto)
        {
            try
            {
                var updatedRecord = await _medicalRecordService.UpdateMedicalRecordAsync(id, updatedRecordDto);
                if (updatedRecord == null) return NotFound($"Medical record with ID {id} not found.");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error while updating medical record with ID {id}: {ex.Message}");
            }
        }

        // DELETE: api/MedicalRecord/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMedicalRecord(int id)
        {
            try
            {
                await _medicalRecordService.DeleteMedicalRecordAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error while deleting medical record with ID {id}: {ex.Message}");
            }
        }
    }
}
