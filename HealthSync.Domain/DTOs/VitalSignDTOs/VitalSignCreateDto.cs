using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.VitalSignDTOs
{
    public class VitalSignCreateDto
    {
        //Use Current user Service to get the patient id
        public int VitalSign_ID { get; set; }
        public string Type { get; set; } //! e.g., Weight, BloodPressure, BloodSugar
        public string Reads { get; set; }
        public DateTime DateTime { get; set; } = DateTime.Now;
    }
}