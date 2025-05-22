using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Basic;

namespace HealthSync.HealthSync.core.Models.Basic
{
    public class MedicalRecord
    {
        public int MedicalRecord_ID { get; set; }
        public int MedicalHistory_ID { get; set; }
        public virtual MedicalHistory MedicalHistory {get; set;}
        public string Category { get; set; }
        public string Type { get; set; }
        public string Details { get; set; }
        public DateTime Date { get; set; }
    }
}