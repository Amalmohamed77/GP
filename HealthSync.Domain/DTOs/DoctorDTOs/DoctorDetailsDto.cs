using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.DoctorDTOs
{
    public class DoctorDetailsDto
    {
        public string Doctor_ID { get; set; }
        public string Specialization { get; set; }
        public int YearsOfExp { get; set; }
    }
}