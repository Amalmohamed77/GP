using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;
using HealthSync.HealthSync.core.Models.Basic;

namespace HealthSync.Core.Models.Basic
{
    public class MedicalHistory
    {
        public int MedicalHistory_ID { get; set; }
        public int Patient_ID { get; set; }
        public virtual Patient Patient {get; set;}
        public virtual IEnumerable<MedicalRecord> MedicalRecords {get; set;}
    }
}