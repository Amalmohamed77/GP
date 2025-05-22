using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.SymptomDTOs;

namespace HealthSync.Core.DTOs.DiseaseDTOs
{
    public class DiseaseDetailsDto
    {
        public int Disease_ID { get; set; }
        public string DiseaseName { get; set; }
        public virtual List<SymptomMinDetailsDto>? Symptoms { get; set; }
    }
}