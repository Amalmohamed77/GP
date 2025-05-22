using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Basic;

namespace HealthSync.Core.Models.Relations
{
    public class DiseaseMedicine
    {
        public int DiseaseMedicine_ID { get; set; }
        public int Disease_ID { get; set; }
        public int Medicine_ID { get; set; }    
        public virtual Disease Disease { get; set; }    
        public virtual Medicine Medicine { get; set; }
    }
}