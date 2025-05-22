using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthSync.Core.consts;

namespace HealthSync.Core.Models.Auth
{
    public class UserType
    {
        public int UserType_Id { get; set; }
        public UserTypesEnum TypeName { get; set; }
    }
}