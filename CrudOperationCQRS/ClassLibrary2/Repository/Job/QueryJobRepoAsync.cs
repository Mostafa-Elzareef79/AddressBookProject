using CoreApplication.context;
using CoreApplication.Interface.Job;
using CoreApplication.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.Job
{
    public class QueryJobRepoAsync : IQueryJobRepoAsync
    {
        private readonly AddressBookContext _context;

        public QueryJobRepoAsync(AddressBookContext context)
        {
            _context = context;
        }

        public async Task<Jobs?> GetByIdAsync(int id, string userId)
        {
            return await _context.Jobs
                .Where(j => j.UserId == userId && j.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Jobs>> GetAllAsync(string userId)
        {
            return await _context.Jobs
                .Where(j => j.UserId == userId)
                .Include(j => j.Department)
                .ToListAsync();
        }

    }
}
