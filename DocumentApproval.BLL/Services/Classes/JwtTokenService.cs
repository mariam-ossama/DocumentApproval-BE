using DocumentApproval.BLL.Services.Interfaces;
using DocumentApproval.BLL.Settings;
using DocumentApproval.DAL.Data.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DocumentApproval.BLL.Services.Classes
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _options;

        public JwtTokenService(IOptions<JwtSettings> options)
        {
            _options = options.Value;
        }
        public string GenerateToken(ApplicationUser user, string role, DateTime expiresAt)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("name", user.UserName ?? string.Empty),
                new("role", role),
                new("department", user.Department.ToString()),
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
