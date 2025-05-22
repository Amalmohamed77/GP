using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace HealthSync.InfraStructure
{
    public class CustomRoleStore : RoleStore<IdentityRole, ApplicationDbContext, string>
    {
        public CustomRoleStore(ApplicationDbContext context) : base(context)
        {
            AutoSaveChanges = false;
        }
    }
}