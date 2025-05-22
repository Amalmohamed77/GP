using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Basic;
using HealthSync.HealthSync.core.Models.Auth;

namespace HealthSync.HealthSync.core.Models.Relations
{
    public class DoctorPatient
    {
        public int DoctorPatient_ID { get; set; }
        public string Patient_ID { get; set; }
        public string Doctor_ID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string AccessLevel { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual IEnumerable<PatientReport> PatientReports { get; set; }
        public virtual IEnumerable<Disease> Diseases { get; set; }
    }
}