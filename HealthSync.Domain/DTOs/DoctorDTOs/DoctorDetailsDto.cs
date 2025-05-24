using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.DoctorDTOs
{
    public class DoctorDetailsDto
    {
        public string Doctor_ID { get; set; }
        public string Doctor_Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public string Specialization { get; set; }
        public int YearsOfExp { get; set; }
    }
}