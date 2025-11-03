using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoApp.Application.Configurations;
using TodoApp.Application.Contracts;
using TodoApp.Application.DTOs.Responses;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepository;
        private readonly IPasswordHasher passwordHasher;
        private readonly JWTConfiguration jWTconfiguration;

        public AuthService(IUserRepository userRepository,JWTConfiguration jWTConfiguration ,IPasswordHasher passwordHasher)
        {
            this.userRepository = userRepository;
            this.passwordHasher = passwordHasher;
            this.jWTconfiguration = jWTConfiguration;
        }

        public async Task<LoginResponseDto?> ValidateUserAndGenerateTokenAsync(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = await userRepository.GetUserAsync(userName, passwordHasher.Hash(password));
          
            if (user == null) return null;

            return GenerateToken(user);
        }

        private LoginResponseDto GenerateToken(User user)
        {
            var jwtKey = jWTconfiguration.Key ?? throw new InvalidOperationException("Jwt:Key not configured");
            var issuer = jWTconfiguration.Issuer;
            var audience = jWTconfiguration.Audience;
            var expiryMinutes = jWTconfiguration.ExpireMinutes;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(expiryMinutes);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var tokenDescriptor = new JwtSecurityToken(
                issuer: string.IsNullOrEmpty(issuer) ? null : issuer,
                audience: string.IsNullOrEmpty(audience) ? null : audience,
                claims: claims,
                notBefore: now,
                expires: expires,
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            return new LoginResponseDto
            {
                Token = tokenString,
                ExpiresAt = expires
            };
        }
    }
}