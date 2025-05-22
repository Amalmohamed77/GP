using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class IsSentDto
    {
        public bool IsSent { get; set; }
        public string Message { get; set; }
    }
}