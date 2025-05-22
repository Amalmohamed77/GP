// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using HealthSync.HealthSync.core.Models.Auth;
// using HealthSync.HealthSync.core.Models.Basic;
//
// namespace HealthSync.HealthSync.core.Models.Relations
// {
//     public class FamilyMembership
//     {
//         public int Membership_ID { get; set; }
//         public int Patient_ID { get; set; }
//         public int Family_ID { get; set; }
//         public string Role { get; set; } //! e.g., Primary, Member
//         public virtual Family Family { get; set; }
//         public virtual Patient Patient { get; set; }
//     }
// }