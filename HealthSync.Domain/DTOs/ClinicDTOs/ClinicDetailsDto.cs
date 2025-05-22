using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.DoctorDTOs;

namespace HealthSync.Core.DTOs.ClinicDTOs
{
    public class ClinicDetailsDto
    {
        public int Clinic_ID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string ContactEmail { get; set; }
        public string ServicesOffered { get; set; }
        public string OperatingHours { get; set; }
        public virtual IEnumerable<DoctorDetailsDto> Doctors { get; set; }
    }
}