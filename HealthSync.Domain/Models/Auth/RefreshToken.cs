using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Core.Models.Auth
{
    [Owned]
    public class RefreshToken
    {
        public string Token { get; set; }
        public DateTime ExpiresOn { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpiresOn;
        public DateTime CreatedOn { get; set; }
        public DateTime? RevokedOn { get; set; }
        public bool IsActive => RevokedOn == null && !IsExpired;
        //public string SessionId { get; set;}
        //public string Client_Id { get; set; }


    }
}

//TODO:Make Refresh Tokens binded with access tokens because user can manipulate the cookie to gain indefinite access token time or
//client side can store the access_token info in the local_storage instead