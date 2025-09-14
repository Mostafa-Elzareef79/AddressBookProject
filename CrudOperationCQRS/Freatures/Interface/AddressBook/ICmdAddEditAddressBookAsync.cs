using CoreApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.AddressBook
{
    public interface ICmdAddEditAddressBookAsync
    {
        Task<AddressBookEntry> AddAsync(AddressBookEntry entry, string userId);
        Task<AddressBookEntry?> EditAsync(AddressBookEntry entry, string userId);
    }
}
