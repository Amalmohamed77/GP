using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class RegisterModel
    {
        [Required, StringLength(50)]
        public string First_Name { get; set; }
        [Required, StringLength(50)]
        public string Last_Name { get; set; }
        [Required, StringLength(50)]
        public string Username { get; set; }
        [Required, StringLength(128), EmailAddress]
        public string Email { get; set; }
        [Required, StringLength(256)]
        public string Password { get; set; }
        [Phone, StringLength(11)]
        public string PhoneNumber { get; set; }
        [Required]
        public string Address { get; set; }
        public string Gender { get; set; }
    }

    public class RegisterProfileModel : RegisterModel
    {
    }
}