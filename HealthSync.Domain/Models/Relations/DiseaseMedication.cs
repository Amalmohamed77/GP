using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Basic;

namespace HealthSync.HealthSync.core.Models.Relations
{
    public class DiseaseMedication
    {
        public int Medication_ID { get; set; }
        public int PatientReport_ID { get; set; }
        public int Medicine_ID { get; set; }
        public int Appointment_ID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public virtual Medicine Medicine { get; set; }
        public virtual PatientReport PatientReport { get; set; }
    }
}