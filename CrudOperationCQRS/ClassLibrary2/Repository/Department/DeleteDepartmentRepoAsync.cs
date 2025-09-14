using CoreApplication.context;
using CoreApplication.Interface.Department;
using CoreApplication.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.Department
{
    public class DeleteDepartmentRepoAsync : IDeleteDepartmentRepoAsync
    {

        private readonly AddressBookContext _context;

        public DeleteDepartmentRepoAsync(AddressBookContext context)
        {
            _context = context;
        }


        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var dept = await _context.Departments
                .Include(d => d.AddressBookEntries)  
                .Include(d => d.Jobs)               
                .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);
            if (dept == null) return false;
            if (dept.Jobs.Any() || dept.AddressBookEntries.Any())
                throw new InvalidOperationException("-3");

            _context.Departments.Remove(dept);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}