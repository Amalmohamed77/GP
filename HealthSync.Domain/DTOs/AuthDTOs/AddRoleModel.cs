using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class AddRoleModel
    {
        [Required]
        public string Role { get; set; }
        [Required]
        public string user_id { get; set; }
    }
}