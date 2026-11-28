using DocumentApproval.DAL.Data.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.DAL.Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public Department Department { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
    }
}
