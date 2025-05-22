using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Basic;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.Core.Models.Relations
{
    public class DiseaseSymptom
    {
        public int Symptom_ID { get; set; }
        public int Disease_ID { get; set; }
        public virtual Symptom Symptom { get; set; }
        public virtual Disease Disease { get; set; }
    }
}