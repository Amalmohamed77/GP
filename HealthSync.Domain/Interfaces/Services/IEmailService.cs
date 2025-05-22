using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendMailAsync(string email, string subject, string htmlMessage);
    }
}