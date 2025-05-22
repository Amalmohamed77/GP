using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.ClinicDTOs
{
    public class ClinicUpdateDto
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string ContactEmail { get; set; }
        public string ServicesOffered { get; set; }
        public string OperatingHours { get; set; }
    }
}