using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class TokenRequestModel
    {
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}