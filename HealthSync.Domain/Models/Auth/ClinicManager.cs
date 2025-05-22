using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;

namespace HealthSync.Core.Models.Auth
{
    public class ClinicManager
    {
        [Key]
        public string Manager_ID { get; set; }
        public User User_Information { get; set; }
        public string AccessLevel { get; set; }
    }
}