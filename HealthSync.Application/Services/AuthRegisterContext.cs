using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.DTOs.AuthDTOs;
using HealthSync.Core.Interfaces.Services;

namespace HealthSync.Application.Services
{
    public class AuthRegisterContext
    {
        private  IRegisterStrategy _registerStrategy;

        public void SetStrategy(IRegisterStrategy strategy)
        {
            _registerStrategy = strategy;
        }
        public async Task<AuthModel> ExecuteStrategy(RegisterModel model)
        {
            var result = await _registerStrategy.Register(model);
            return result;
        }
    }
}