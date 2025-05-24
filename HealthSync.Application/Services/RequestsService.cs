using HealthSync.Core.DTOs;
using HealthSync.Core.DTOs.DashboardDTOS;
using HealthSync.Core.Helpers;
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
        public async Task<PendingRequestDto> GetAllPendingRequest()
        {
            var requests = _unitOfWork.PendingRequests.GetRequests();
            return await requests;
        }

        public async Task<PendingRequestDto> ActiveDoctors()
        {
            var requests = _unitOfWork.PendingRequests.GetDoctor();
            return await requests;
        }
        public async Task<PendingRequestDto> ActivePatient()
        {
            var requests = _unitOfWork.PendingRequests.GetPatient();
            return await requests;
        }

        public async Task<PendingRequestDto> ActiveClinics()
        {
            var requests = _unitOfWork.PendingRequests.GetClinics();
            return await requests;
        }
        public async Task<RequestDetails> GetDetails()
        {
            var requests = _unitOfWork.RequestDetails.GetDetails();
            return await requests;
        }

        public Task<string> UpdateUser(string doctorId,RequestsType status)
        {

            var requests = _unitOfWork.Doctors.UpdateUser(doctorId,status);
            return requests;
        }
        public Task<string> UpdateClinic(int doctorId,RequestsType status)
        {

            var requests = _unitOfWork.Clinics.UpdateClinic(doctorId,status);
            return requests;
        }
    }
}