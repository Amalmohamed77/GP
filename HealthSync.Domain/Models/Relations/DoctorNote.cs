using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.HealthSync.core.Models.Relations
{
    public class DoctorNote
    {
        public int Note_ID { get; set; }
        public int Doctor_ID { get; set; }
        public int Patient_ID { get; set; }
        public string Note { get; set; }
        public DateTime Date { get; set; }
    }
}