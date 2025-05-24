using HealthSync.Core.DTOs;
using HealthSync.Core.DTOs.DashboardDTOS;
using HealthSync.Core.Helpers;

namespace HealthSync.Core.Interfaces.Services
{

    public interface IRequests
    {
        public Task<PendingRequestDto> GetAllPendingRequest();
        public Task<PendingRequestDto> ActiveDoctors();
        public Task<PendingRequestDto> ActivePatient();
        public Task<PendingRequestDto> ActiveClinics();
        public Task<RequestDetails> GetDetails();
        public Task<string> UpdateUser(string doctorId,RequestsType status);
        public Task<string> UpdateClinic(int doctorId,RequestsType status);
    }
}