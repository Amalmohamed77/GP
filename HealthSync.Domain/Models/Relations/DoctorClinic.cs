using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.HealthSync.core.Models.Relations
{
    public class DoctorClinic
    {
        public int DoctorClinic_ID { get; set; }
        public int Clinic_ID { get; set; }
        public string Doctor_ID { get; set; }
        public virtual Doctor Doctor { get; set; }
        public virtual Clinic Clinic { get; set; }
        public virtual IEnumerable<Appointment> Appointments { get; set; }
        public virtual IEnumerable<Patient> Patients { get; set; }
    }
}