using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class RoleAssignmentRequest
    {
        public string Role { get; set; } // E.g., "Doctor", "Patient"
    public object RoleSpecificData { get; set; } // Dynamic data for role
    }
}