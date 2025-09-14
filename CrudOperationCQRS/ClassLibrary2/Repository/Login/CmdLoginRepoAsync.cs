
using CoreApplication.context;
using CoreApplication.features.Auth.Commands.CmdLogin;
using CoreApplication.Interface.Login;
using CoreApplication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.Login
{
    public class CmdLoginRepoAsync : ICmdLoginRepoAsync
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly AddressBookContext _context;

        public CmdLoginRepoAsync(UserManager<ApplicationUser> userManager, IConfiguration configuration, AddressBookContext context)
        {
            _userManager = userManager;
            _configuration = configuration;
            _context = context;
        }

        public async Task<LoginResponse> LoginAsync(CmdLogin data)
        {
            var user = await _userManager.Users
         .AsNoTracking()
         .FirstOrDefaultAsync(u => u.Email == data.Email);

            if (user == null)
                return null;

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, data.Password);

            if (!isPasswordValid)
                return null;


            // Generate JWT
            var tokenHandler = new JwtSecurityTokenHandler();
            var secret = _configuration["JWT:Key"];
            var key = Encoding.ASCII.GetBytes(secret);


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email)
    }),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _configuration["JWT:Issuer"],
                Audience = _configuration["JWT:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };


            var token = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(token);
            var refresh = GenerateRefreshToken();
            var existingTokens = await _context.UserRefreshTokens
    .Where(x => x.UserId == user.Id && !x.IsRevoked && x.ExpiryDate > DateTime.UtcNow)
    .ToListAsync();

            foreach (var toke in existingTokens)
            {
                toke.IsRevoked = true; 
            }
            if (refresh != null)
            {
                var refreshTokenEntity = new UserRefreshToken
                {
                    UserId = user.Id,
                    Token = refresh,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    IsRevoked = false
                };

                _context.UserRefreshTokens.Add(refreshTokenEntity); 
                await _context.SaveChangesAsync();

            }

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refresh,
                ExpireDate = tokenDescriptor.Expires ?? DateTime.UtcNow.AddHours(1),
                UserId = user.Id,
                Email = user.Email,
                FullName = user.UserName  
            };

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
