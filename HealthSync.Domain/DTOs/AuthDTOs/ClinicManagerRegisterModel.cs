using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class ClinicManagerRegisterModel : RegisterProfileModel
    {
        [Required]
        public string AccessLevel { get; set; }

        [Required]
        public string ManagedClinics { get; set; } // This can be comma-separated IDs or name
    }
}