using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.HealthSync.core.Models.Relations
{
    public class HealthAlert
    {
        public int Alert_ID { get; set; }
        public int User_ID { get; set; }
        public int VitalSign_ID { get; set; }
        public string AlertMessage { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public bool ResolvedStatus { get; set; }    
    }
}