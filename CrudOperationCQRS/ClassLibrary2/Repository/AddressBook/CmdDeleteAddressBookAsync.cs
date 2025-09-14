using CoreApplication.context;
using CoreApplication.Interface.AddressBook;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.AddressBook
{
    public class CmdDeleteAddressBookAsync : ICmdDeleteAddressBookAsync
    {
        private readonly AddressBookContext _context;

        public CmdDeleteAddressBookAsync(AddressBookContext context)
        {
            _context = context;
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var entry = await _context.AddressBookEntries
                                      .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

            if (entry == null)
                return false;

            _context.AddressBookEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
