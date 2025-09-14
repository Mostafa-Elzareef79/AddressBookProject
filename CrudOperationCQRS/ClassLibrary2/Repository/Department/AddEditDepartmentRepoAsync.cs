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
    public class AddEditDepartmentRepoAsync : IAddEditDepartmentRepoAsync
    {

        private readonly AddressBookContext _context;

        public AddEditDepartmentRepoAsync(AddressBookContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Departments dept)
        {
            _context.Departments.Add(dept);
            await _context.SaveChangesAsync();
            return dept.Id;
        }

        public async Task<bool> UpdateAsync(Departments dept)
        {
            var existing = await _context.Departments.FirstOrDefaultAsync(d => d.Id == dept.Id && d.UserId == dept.UserId);
            if (existing == null) return false;

            existing.Name = dept.Name;
            existing.Descreption = dept.Descreption;
            await _context.SaveChangesAsync();
            return true;
        }

    }
}