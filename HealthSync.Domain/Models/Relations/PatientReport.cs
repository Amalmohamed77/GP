using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Basic;

namespace HealthSync.HealthSync.core.Models.Relations
{
    public class PatientReport
    {
        public int PatientReport_ID { get; set; }
        public int Disease_ID { get; set; }
        public int MedicalRecord_ID { get; set; }
        public int DoctorPatient_ID { get; set; }
        public string DiseaseName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CurrentStatus { get; set; }
        public virtual DoctorPatient DoctorPatient { get; set; }
        public virtual IEnumerable<Medicine> Medicines { get; set; }
        public virtual IEnumerable<DiseaseMedication> DiseaseMedications { get; set; }
        public virtual Disease Disease { get; set; }
    }
}