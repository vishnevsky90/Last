using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AwesomeNetwork.Models.Users
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string MiddleName { get; set; }

        public DateTime BirthDate { get; set; }
        public string AvatarUrl { get; set; }
        public string Status { get; set; }          
        public string About { get; set; }
        public string GetFullName()
        {
            return $"{LastName} {FirstName} {MiddleName}".Trim();
        }
    }
}
