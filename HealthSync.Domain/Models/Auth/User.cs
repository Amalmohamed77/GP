using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.Models.Auth;
using Microsoft.AspNetCore.Identity;

namespace HealthSync.HealthSync.core.Models.Auth
{
    public class User : IdentityUser<string>
    {
 
        public DateTime DOB { get; set; }
        public string? UserType { get; set; }
        public string Gender { get; set; }
        public int Status { get; set; }
        public string Address { get; set; }
        public bool IsDeleted { get; set; } = false;
        public ICollection<RefreshToken> RefreshTokens { get; set; }
    }
}