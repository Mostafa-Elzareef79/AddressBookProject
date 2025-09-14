using CoreApplication.context;
using CoreApplication.Interface.AddressBook;
using CoreApplication.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.AddressBook
{
    public class CmdAddEditAddressBookAsync : ICmdAddEditAddressBookAsync
    {
        private readonly AddressBookContext _context;

        public CmdAddEditAddressBookAsync(AddressBookContext context)
        {
            _context = context;
        }

        public async Task<AddressBookEntry> AddAsync(AddressBookEntry entry, string userId)
        {
            entry.UserId = userId;
            _context.AddressBookEntries.Add(entry);
            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<AddressBookEntry?> EditAsync(AddressBookEntry entry, string userId)
        {
            var existing = await _context.AddressBookEntries
                .FirstOrDefaultAsync(e => e.Id == entry.Id && e.UserId == userId);

            if (existing == null)
                return null;

            existing.FullName = entry.FullName;
            existing.JobId = entry.JobId;
            existing.DepartmentId = entry.DepartmentId;
            existing.MobileNumber = entry.MobileNumber;
            existing.DateOfBirth = entry.DateOfBirth;
            existing.Address = entry.Address;
            existing.Email = entry.Email;
            existing.Password = entry.Password;
            existing.PhotoUrl = entry.PhotoUrl;
            existing.PhotoName = entry.PhotoName;

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
