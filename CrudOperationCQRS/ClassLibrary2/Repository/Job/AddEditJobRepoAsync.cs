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
    public class AddEditJobRepoAsync : IAddEditJobRepoAsync
    {
        private readonly AddressBookContext _context;

        public AddEditJobRepoAsync(AddressBookContext context)
        {
            _context = context;
        }


        public async Task<int> AddAsync(Jobs job, string userId)
        {
            job.UserId = userId;
            var dept = await _context.Departments
                .Where(d => d.UserId == userId && d.Id == job.DepartmentId)
                .FirstOrDefaultAsync();

            if (dept == null)
                throw new Exception("Department not found");

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();
            return job.Id;
        }

        public async Task<bool> UpdateAsync(Jobs job, string userId)
        {
            var existing = await _context.Jobs
                .Where(j => j.UserId == userId && j.Id == job.Id)
                .FirstOrDefaultAsync();


            if (existing == null) return false;

            existing.Title = job.Title;
            existing.DepartmentId = job.DepartmentId;  
            existing.Descreption=job.Descreption;


            await _context.SaveChangesAsync();
            return true;
        }
 }
}
