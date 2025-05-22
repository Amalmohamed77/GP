using System.ComponentModel.DataAnnotations;

namespace HealthSync.Core.DTOs.AuthDTOs
{

    public class AdminRegisterModel : RegisterProfileModel
    {
        [Required]
        public string AccessLevel { get; set; } 
    }
}