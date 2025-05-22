using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.SymptomDTOs
{
    public class SymptomMinDetailsDto
    {
        [JsonIgnore]
        public int Symptom_ID { get; set; }
        public string Type { get; set; }
        public string Level { get; set; }
    }
}