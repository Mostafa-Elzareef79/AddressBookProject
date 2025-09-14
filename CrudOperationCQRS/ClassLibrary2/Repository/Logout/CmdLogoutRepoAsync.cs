using CoreApplication.context;
using CoreApplication.Interface.Logout;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.Logout
{
    public class CmdLogoutRepoAsync : ICmdLogoutRepoAsync
    {
        private readonly AddressBookContext _context;

        public CmdLogoutRepoAsync(AddressBookContext context)
        {
            _context = context;
        }

        public async Task<bool> LogoutAsync(string userId)
        {
            var tokens = await _context.UserRefreshTokens
                .Where(x => x.UserId == userId.ToString() && !x.IsRevoked)
                .ToListAsync();

            if (!tokens.Any())
                return false;

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }

}
