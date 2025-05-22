using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Basic;
using HealthSync.Core.Models.Relations;

namespace HealthSync.HealthSync.core.Models.Basic
{
    public class Symptom
    {
        public int Symptom_ID { get; set; }
        public string Type { get; set; }
        public string Level { get; set; }
        public virtual IEnumerable<Disease> Diseases { get; set; }
        public virtual IEnumerable<DiseaseSymptom> SymptomDiseases { get; set; }
    }
}