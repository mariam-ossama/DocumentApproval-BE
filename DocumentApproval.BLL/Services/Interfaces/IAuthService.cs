using DocumentApproval.BLL.Common.Results;
using DocumentApproval.BLL.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
        Task<Result<UserDto>> GetCurrentUserAsync(string userId);
    }
}
