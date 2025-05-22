using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthSync.Core.consts
{
    public class UserTypesEnum
    {
        public static readonly UserTypesEnum Admin = new UserTypesEnum("Admin", "ADMIN");
        public static readonly UserTypesEnum Patient = new UserTypesEnum("Patient", "PATIENT");
        public static readonly UserTypesEnum Doctor = new UserTypesEnum("Doctor", "DOCTOR");
        public static readonly UserTypesEnum ClinicManager = new UserTypesEnum("ClinicManager", "CLINICMANAGER");
        public static readonly UserTypesEnum OrganizationAdmin = new UserTypesEnum("OrganizationAdmin", "ORGADMIN");

        private UserTypesEnum(string name, string normalized_name)
        {
            Name = name;
            NormalizedName = normalized_name;
        }

        public string Name { get; private set; }
        public string NormalizedName { get; private set; }

        private static readonly Dictionary<string, UserTypesEnum> _userTypeMap = new Dictionary<string, UserTypesEnum>
        {
            { Admin.NormalizedName, Admin },
            { Patient.NormalizedName, Patient },
            { Doctor.NormalizedName, Doctor },
            { ClinicManager.NormalizedName, ClinicManager },
            { OrganizationAdmin.NormalizedName, OrganizationAdmin }
        };

        public override string ToString()
        {
            return Name;
        }

        public static UserTypesEnum GetByName(string name)
        {
            if (_userTypeMap.TryGetValue(name.ToUpper(), out var userType))
            {
                return userType;
            }
            throw new ArgumentException($"Invalid user type name: {name}", nameof(name));
        }
    }
}