
using HealthSync.InfraStructure;
using HealthSync.HealthSync.core.Models.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace EduStream.core.Helpers;

public class CustomUserStore : UserStore<User,IdentityRole,ApplicationDbContext,string>
{
    public CustomUserStore(ApplicationDbContext context) : base(context)
    {
        AutoSaveChanges = false;
    }
    

    
}