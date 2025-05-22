using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.HealthSync.core.Models.Auth;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class UserAuthModel
    {
        public User User { get; set; }
        public bool IsValid { get; set; }
        public string Message { get; set; }
    }
}