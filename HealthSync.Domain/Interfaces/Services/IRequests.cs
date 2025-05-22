namespace HealthSync.Core.Interfaces.Services
{

    public interface IRequests
    {
        public Task<PendingRequestDTO> GetAllPendingRequest();
    }
}