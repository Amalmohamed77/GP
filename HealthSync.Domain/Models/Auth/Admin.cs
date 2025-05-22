using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.HealthSync.core.Models.Auth
{
    public class Admin
    {
        public string Admin_ID { get; set; }
        public User User_Information { get; set; }
        public string AccessLevel { get; set; }
    }
}