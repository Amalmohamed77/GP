using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class OrganizationAdminRegisterModel : RegisterModel
    {
        [Required]
        public string AccessLevel { get; set; }
    }
}