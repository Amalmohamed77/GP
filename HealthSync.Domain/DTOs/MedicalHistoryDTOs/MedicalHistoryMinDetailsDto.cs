using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.MedicalRecordDTOs;

namespace HealthSync.Core.DTOs.MedicalHistoryDTOs
{
    public class MedicalHistoryMinDetailsDto
    {
        public int MedicalHistory_ID { get; set; }
        public int Patient_ID { get; set; }
        public virtual IEnumerable<MedicalRecordMinDetailsDto> MedicalRecords {get; set;}
    }
}