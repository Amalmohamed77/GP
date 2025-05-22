using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.HealthSync.core.Models.Basic
{
    public class Organization
    {
        public int Organization_ID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public virtual IEnumerable<Clinic> Clinics { get; set; }
    }
}