using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;

namespace HealthSync.HealthSync.core.Models.Relations
{
    public class Appointment
    {
        public int Appointment_ID { get; set; }
        public int DoctorClinic_ID { get; set; }
        public virtual string  Doctor_ID { get; set; }
        public virtual int  Clinic_ID { get; set; }
        public string Patient_ID { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string ReasonForVisit { get; set; }
        public string Status { get; set; }
        public virtual DoctorClinic DoctorClinic { get; set; }
        public virtual Patient Patient { get; set; }
    }
}