using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Basic;
using HealthSync.HealthSync.core.Models.Relations;

namespace HealthSync.HealthSync.core.Models.Auth
{
    public class Doctor
    {
        public string Doctor_ID { get; set; }
        public User UserInformation { get; set; }
        public string Specialization { get; set; }
        public int YearsOfExp { get; set; }
        public virtual IEnumerable<Patient> Patients { get; set; }
        public virtual IEnumerable<DoctorPatient> DoctorPatients { get; set; }
        public virtual IEnumerable<Clinic> Clinics { get; set; }
        public virtual IEnumerable<DoctorClinic> DoctorClinics { get; set; }
    }
}