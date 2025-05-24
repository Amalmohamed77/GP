using HealthSync.Application.Services;
using HealthSync.Core.DTOs;
using HealthSync.Core.DTOs.DashboardDTOS;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HealthSync.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController:ControllerBase
    {
        private IRequests _requestsService { get; set; }
        
        public DashboardController(IRequests requestsService)
        {
            _requestsService = requestsService;
        }
        [HttpGet("")]
        public async Task<ActionResult> PendingRequests()
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var requests = await _requestsService.GetAllPendingRequest();
            return Ok(requests);
        }
        [HttpGet("ActiveDoctors")]
        public async Task<ActionResult> GetActiveDoctors()
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var doctorRequests = await _requestsService.ActiveDoctors();
            return Ok(doctorRequests);
        }
        [HttpGet("ActivePatient")]
        public async Task<ActionResult> GetActivePatient()
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var doctorRequests = await _requestsService.ActivePatient();
            return Ok(doctorRequests);
        }
        [HttpGet("ActiveClinics")]
        public async Task<ActionResult> GetActiveClinics()
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var doctorRequests = await _requestsService.ActiveClinics();
            return Ok(doctorRequests);
        }
        [HttpGet("GetDetails")]
        public async Task<ActionResult> GetRequestsDetails()
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var requestDetails = _requestsService.GetDetails().Result;
            return Ok(requestDetails);
        }
        [HttpPost("DoctorApprove")]
        public async Task<ActionResult> ApprovedDoctor([FromQuery] string doctorId, [FromQuery] RequestsType status)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var approve = _requestsService.UpdateUser(doctorId,status).Result;
            return Ok($"{approve}");
        }
        [HttpPost("ClinicApprove")]
        public async Task<ActionResult> ApprovedClinic([FromQuery] int clinicId, [FromQuery] RequestsType status)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var approve = _requestsService.UpdateClinic(clinicId,status).Result;
            return Ok($"{approve}");
        }
    }
}