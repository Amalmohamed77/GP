using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.MedicalRecordDTOs
{
    public class MedicalRecordMinDetailsDto
    {
        public int MedicalRecord_ID { get; set; }
        public string Category { get; set; }
        public string Type { get; set; }
        public string Details { get; set; }
        public DateTime Date { get; set; }
    }
}