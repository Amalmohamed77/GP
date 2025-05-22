using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;

namespace HealthSync.HealthSync.core.Models.Basic
{
    public class VitalSign
    {
        public int VitalSign_ID { get; set; }
        public string Patient_ID { get; set; }
        public string Type { get; set; } //! e.g., Weight, BloodPressure, BloodSugar
        public string Reads { get; set; }
        public DateTime DateTime { get; set; }
        public virtual Patient Patient { get; set; }
    }
}