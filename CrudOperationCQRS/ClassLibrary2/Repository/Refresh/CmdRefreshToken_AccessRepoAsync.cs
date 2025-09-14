using CoreApplication.context;
using CoreApplication.features.Auth.Commands.CmdRefreshToken;
using CoreApplication.Interface.Refresh;
using CoreApplication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using resourses;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.Refresh
{
    public class CmdRefreshToken_AccessRepoAsync : ICmdRefreshToken_AccessRepoAsync
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AddressBookContext _context;
        private readonly IConfiguration _configuration;

        public CmdRefreshToken_AccessRepoAsync(
            UserManager<ApplicationUser> userManager,
            AddressBookContext context,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _context = context;
            _configuration = configuration;
        }

        public async Task<AccessTokenResponse?> RefreshAccessTokenAsync(CmdRefreshToken_Access refreshToken)
        {
            try
            {
                var tokenEntity = await _context.UserRefreshTokens
                    .AsTracking()
                    .FirstOrDefaultAsync(x => x.Token == refreshToken.RefreshToken);

                if (tokenEntity == null || tokenEntity.IsRevoked || tokenEntity.ExpiryDate <= DateTime.UtcNow)
                {
                    return null; 
                }
                string userCurrent = refreshToken?.UserId.ToString() ?? "";
                if (tokenEntity.UserId != userCurrent)
                {
                    return null;
                }
                var user = await _userManager.FindByIdAsync(tokenEntity.UserId);
                if (user == null)
                {
                    tokenEntity.IsRevoked = true;
                    await _context.SaveChangesAsync();
                    return null;
                }

                // Revoke old refresh token
                tokenEntity.IsRevoked = true;
                _context.UserRefreshTokens.Update(tokenEntity);
                await _context.SaveChangesAsync();

                // Generate new tokens
                var accessToken = GenerateAccessToken(user);
                var newRefreshToken = GenerateRefreshToken();

                var newRefreshEntity = new UserRefreshToken
                {
                    UserId = user.Id,
                    Token = newRefreshToken,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    IsRevoked = false
                };

                _context.UserRefreshTokens.Add(newRefreshEntity);
                await _context.SaveChangesAsync();

                return new AccessTokenResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = newRefreshToken,
                    ExpireDate = DateTime.UtcNow.AddHours(1)
                };
            }
            catch
            {
                return null; 
            }
        }

        private string GenerateAccessToken(ApplicationUser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var secret = _configuration["JWT:Key"];
            var key = Encoding.ASCII.GetBytes(secret);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _configuration["JWT:Issuer"],
                Audience = _configuration["JWT:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
                return Convert.ToBase64String(randomBytes);
            }
        }
    }
}
