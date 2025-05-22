using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Relations;
using HealthSync.HealthSync.core.Models.Basic;
using HealthSync.HealthSync.core.Models.Relations;

namespace HealthSync.Core.Models.Basic
{
    public class Disease
    {
        public int Disease_ID { get; set; }
        public string DiseaseName { get; set; }
        public virtual ICollection<Symptom> Symptoms { get; set; }
        public virtual ICollection<DiseaseSymptom> DiseaseSymptoms { get; set; }
        public virtual ICollection<DoctorPatient> DoctorPatients { get; set; }
        public virtual IEnumerable<Medicine> Medicines { get; set; }
        public virtual IEnumerable<DiseaseMedicine> DiseaseMedicines { get; set; }
        public virtual IEnumerable<PatientReport> PatientReports { get; set; }
        
    }
}