using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.HealthSync.core.Models.Basic
{
    public class EmployeeHealthRecord
    {
        public int Record_ID { get; set; }
        public int Organization_ID { get; set; }
        public int Patient_ID { get; set; }
        public string HealthStatus { get; set; }
        public DateTime LastCheckDate { get; set; }
    }
}