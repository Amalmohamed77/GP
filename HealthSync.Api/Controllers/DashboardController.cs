using HealthSync.Application.Services;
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
            PendingRequestDTO requests = await _requestsService.GetAllPendingRequest();
            return Ok(requests);
        }
    }
}