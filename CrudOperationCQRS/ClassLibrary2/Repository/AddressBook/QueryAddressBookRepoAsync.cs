using CoreApplication.context;
using CoreApplication.features.AddressBook.Queries.GetAddressBookQuery;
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
    public class QueryAddressBookRepoAsync : IQueryAddressBookRepoAsync
    {
        private readonly AddressBookContext _context;

        public QueryAddressBookRepoAsync(AddressBookContext context)
        {
            _context = context;
        }

        public async Task<AddressBookEntry?> GetByIdAsync(int id, string userId)
        {
            return await _context.AddressBookEntries
                .Include(a => a.Department)
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        }
        public async Task<List<AddressBookEntry>?> GetAllAddressBooksAsync( string userId)
        {
            return await _context.AddressBookEntries
      .Include(a => a.Department)
      .Include(a => a.Job)
      .Where(a => a.UserId == userId)
      .ToListAsync();
        }

        public async Task<List<SearchAddressBooksData>> SearchAsync(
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
            int? pageSize)
        {
            var query = _context.AddressBookEntries
                .AsNoTracking()
                .Include(e => e.Job)
                .Include(e => e.Department)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(e => e.UserId == userId);

            if (!string.IsNullOrWhiteSpace(fullName))
                query = query.Where(e => EF.Functions.Like(e.FullName, $"%{fullName}%"));

            if (jobId.HasValue && jobId > 0)
                query = query.Where(e => e.JobId == jobId.Value);

            if (departmentId.HasValue && departmentId > 0)
                query = query.Where(e => e.DepartmentId == departmentId.Value);

            if (!string.IsNullOrWhiteSpace(mobileNumber))
                query = query.Where(e => EF.Functions.Like(e.MobileNumber, $"%{mobileNumber}%"));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(e => EF.Functions.Like(e.Email, $"%{email}%"));

            if (!string.IsNullOrWhiteSpace(address))
                query = query.Where(e => EF.Functions.Like(e.Address, $"%{address}%"));

            if (dateOfBirthFrom.HasValue)
                query = query.Where(e => e.DateOfBirth >= dateOfBirthFrom.Value);

            if (dateOfBirthTo.HasValue)
                query = query.Where(e => e.DateOfBirth <= dateOfBirthTo.Value);

            if (page.HasValue && pageSize.HasValue && page > 0 && pageSize > 0)
            {
                var skip = (page.Value - 1) * pageSize.Value;
                query = query.Skip(skip).Take(pageSize.Value);
            }

            return await query.Select(e => new SearchAddressBooksData
            {
                Id = e.Id,
                FullName = e.FullName,
                JobId = e.JobId,
                JobTitle = e.Job.Title,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name,
                MobileNumber = e.MobileNumber,
                DateOfBirth = e.DateOfBirth,
                Address = e.Address,
                Email = e.Email,
                PhotoUrl = e.PhotoUrl,
                PhotoName = e.PhotoName,
                UserId = e.UserId
            }).ToListAsync();
        }
    }


}
