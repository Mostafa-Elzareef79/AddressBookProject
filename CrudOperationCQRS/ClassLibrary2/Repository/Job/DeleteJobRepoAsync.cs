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
    public class DeleteJobRepoAsync : IDeleteJobRepoAsync
    {
        private readonly AddressBookContext _context;

        public DeleteJobRepoAsync(AddressBookContext context)
        {
            _context = context;
        }



        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var job = await _context.Jobs
                .Where(j => j.UserId == userId && j.Id == id)
                .FirstOrDefaultAsync();

            if (job == null) return false;

            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
