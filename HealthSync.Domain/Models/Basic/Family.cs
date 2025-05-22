using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;
using HealthSync.HealthSync.core.Models.Relations;

namespace HealthSync.HealthSync.core.Models.Basic
{
    public class Family
    {
        public string Patient_ID { get; set; }
        public int Family_ID { get; set; }
        public string FamilyName { get; set; }
        public string Role { get; set; }
        public virtual ICollection<Patient> Patients { get; set; }

    }
}