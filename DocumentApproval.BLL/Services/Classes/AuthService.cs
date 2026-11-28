using Azure;
using DocumentApproval.BLL.Common.Errors;
using DocumentApproval.BLL.Common.Results;
using DocumentApproval.BLL.DTOs.Auth;
using DocumentApproval.BLL.Services.Helpers;
using DocumentApproval.BLL.Services.Interfaces;
using DocumentApproval.BLL.Settings;
using DocumentApproval.DAL.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace DocumentApproval.BLL.Services.Classes
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly JwtSettings _options;

        public AuthService(UserManager<ApplicationUser> userManager,
                           IJwtTokenService jwtTokenService,
                           IOptions<JwtSettings> options)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
            _options = options.Value;
        }
        public async Task<Result<UserDto>>
            GetCurrentUserAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Result<UserDto>.Failure(
                    AuthErrors.InvalidUser);
            }

            var user = await _userManager.FindByIdAsync(
                userId);

            if (user is null)
            {
                return Result<UserDto>.Failure(
                    AuthErrors.InvalidUser);
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return Result<UserDto>.Failure(
                    AuthErrors.InvalidUser);
            }

            return await AuthHelper.MapUserAsync(user,_userManager);
        }

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Username.Trim());
            if (user == null)
                return Result<LoginResponse>.Failure(AuthErrors.InvalidCredentials);

            if (await _userManager.IsLockedOutAsync(user))
                return Result<LoginResponse>.Failure(AuthErrors.InvalidCredentials);

            var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);
            if(!validPassword)
            {
                var result = await _userManager.AccessFailedAsync(user);
                if(!result.Succeeded)
                    throw new InvalidOperationException("Failed to update Login attempt.");
                return Result<LoginResponse>.Failure(AuthErrors.InvalidCredentials);
            }

            var resetResult =await _userManager.ResetAccessFailedCountAsync(user);

            AuthHelper.EnsureIdentitySucceeded(resetResult);

            var userResult = await AuthHelper.MapUserAsync(user, _userManager);

            if (userResult.IsFailure)
            {
                return Result<LoginResponse>.Failure(
                    AuthErrors.InvalidCredentials);
            }
            var userDto = userResult.Value;

            var expiresAt = DateTime.UtcNow.AddMinutes(
            _options.ExpirationMinutes);

            var token = _jwtTokenService.GenerateToken(
                user,
                userDto.Role,
                expiresAt);

            var response = new LoginResponse
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresAt = expiresAt,
                User = userDto
            };

            return Result<LoginResponse>.Success(response);
        }
    }
}
