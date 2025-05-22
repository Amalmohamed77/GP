using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Relations;
using HealthSync.HealthSync.core.Models.Relations;

namespace HealthSync.Core.Models.Basic
{
    public class Medicine
    {
        public int Medicine_ID { get; set; }
        public string DrugName { get; set; }
        public int Dosage { get; set; } 
        public string PatientCategory { get; set; }
        public string Instructions { get; set; }
        public virtual IEnumerable<Disease> Diseases { get; set; }
        public virtual IEnumerable<DiseaseMedicine> MedicineDiseases { get; set; }
        public virtual IEnumerable<PatientReport> PatientReports { get; set; }
        public virtual IEnumerable<DiseaseMedication> DiseaseMedications { get; set; }
    }
}