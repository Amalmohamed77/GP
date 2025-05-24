using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;
using HealthSync.HealthSync.core.Models.Relations;

namespace HealthSync.HealthSync.core.Models.Basic
{
    public class Clinic
    {
        public int Clinic_ID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string ContactEmail { get; set; }
        public string ServicesOffered { get; set; }
        public string OperatingHours { get; set; }
        public bool IsDeleted { get; set; }
        public int Status { get; set; }
        public virtual IEnumerable<Doctor> Doctors { get; set; }
        public virtual IEnumerable<DoctorClinic> ClinicDoctors { get; set; }
        public virtual Organization Organization { get; set; }
        public int Organization_ID { get; set; }
    }
}