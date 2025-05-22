using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.DiseaseDTOs
{
    public class DiseaseMinDetailsDto
    {
        [JsonIgnore]
        public int Disease_ID { get; set; }
        public string DiseaseName { get; set; }
    }
}