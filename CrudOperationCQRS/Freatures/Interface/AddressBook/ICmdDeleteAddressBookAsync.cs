using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.AddressBook
{
    public interface ICmdDeleteAddressBookAsync
    {
        Task<bool> DeleteAsync(int id, string userId);
    }
}
