using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Application.Services
{

    public class RequestsService:IRequests
    {
        public readonly IUnitOfWork _unitOfWork;

        public RequestsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<PendingRequestDTO> GetAllPendingRequest()
        {
            var requests = _unitOfWork.PendingRequests.GetRequests();
            return await requests;
        }
    }
}