using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class DoctorRegisterModel  : RegisterProfileModel
    {
        [Required]
        public string Specialization { get; set; }
        [Required]
        public int YearsOfExperience { get; set; }
    }
}