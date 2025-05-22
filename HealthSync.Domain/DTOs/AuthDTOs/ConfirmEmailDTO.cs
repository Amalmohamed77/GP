using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.DTOs.AuthDTOs
{
    public class ConfirmEmailDTO
    {
        public string Message { get; set; }
        public bool IsConfirmed { get; set; }
    }
}