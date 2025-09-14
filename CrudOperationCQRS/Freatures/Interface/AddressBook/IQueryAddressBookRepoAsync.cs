using CoreApplication.features.AddressBook.Queries.GetAddressBookQuery;
using CoreApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.AddressBook
{
    public interface IQueryAddressBookRepoAsync
    {
        Task<List<SearchAddressBooksData>> SearchAsync(
            string? fullName,
            int? jobId,
            int? departmentId,
            string? mobileNumber,
            string? email,
            string? address,
            DateTime? dateOfBirthFrom,
            DateTime? dateOfBirthTo,
            string? userId,
            int? page,
            int? pageSize);

        Task<AddressBookEntry?> GetByIdAsync(int id, string userId);
        Task<List<AddressBookEntry>?> GetAllAddressBooksAsync( string userId);
    }


}
