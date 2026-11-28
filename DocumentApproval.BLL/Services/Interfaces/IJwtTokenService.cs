using DocumentApproval.DAL.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Services.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(ApplicationUser user,string role,DateTime expiresAt);
    }
}
