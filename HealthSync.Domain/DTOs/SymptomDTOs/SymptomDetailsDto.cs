using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.DiseaseDTOs;

namespace HealthSync.Core.DTOs.SymptomDTOs
{
    public class SymptomDetailsDto
    {
        public int Symptom_ID { get; set; }
        public string Type { get; set; }
        public string Level { get; set; }
        public virtual IEnumerable<DiseaseMinDetailsDto> Diseases { get; set; }
    }
}