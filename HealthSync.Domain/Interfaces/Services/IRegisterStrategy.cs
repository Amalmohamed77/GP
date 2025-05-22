using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.AuthDTOs;

namespace HealthSync.Core.Interfaces.Services
{
    public interface IRegisterStrategy
    {
        Task<AuthModel> Register(RegisterModel model);
    }
}