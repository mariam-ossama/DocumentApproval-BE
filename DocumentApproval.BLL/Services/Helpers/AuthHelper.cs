using DocumentApproval.BLL.Common.Errors;
using DocumentApproval.BLL.Common.Results;
using DocumentApproval.BLL.DTOs.Auth;
using DocumentApproval.DAL.Data.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Services.Helpers
{
    public static class AuthHelper
    {
        public static async Task<Result<UserDto>> MapUserAsync(ApplicationUser user, UserManager<ApplicationUser> userManager)
        {
            var roles = await userManager.GetRolesAsync(user);

            if (roles.Count != 1)
            {
                return Result<UserDto>.Failure(AuthErrors.InvalidRole);
            }

            var role = roles[0];

            if (role != AppRoles.Engineer &&role != AppRoles.Manager)
            {
                return Result<UserDto>.Failure(AuthErrors.InvalidRole);
            }

            var userDto = new UserDto
            {
                Id = user.Id,
                Username = user.UserName ?? string.Empty,
                FullName = user.FullName,
                Role = role,
                Department = user.Department.ToString(),
                JobTitle = user.JobTitle,
                Sector = user.Sector
            };

            return Result<UserDto>.Success(userDto);
        }

        public static void EnsureIdentitySucceeded(IdentityResult result)
        {
            if (result.Succeeded)
            {
                return;
            }

            var errors = string.Join(
                "; ",
                result.Errors.Select(
                    error => error.Description));

            throw new InvalidOperationException($"Identity operation failed: {errors}");
        }
    }
}
