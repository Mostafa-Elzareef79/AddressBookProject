using CoreApplication.context;
using CoreApplication.Interface.Department;
using CoreApplication.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static precistance.Repository.Department.QueryDepartmentRepoAsync;

namespace precistance.Repository.Department
{
    public class QueryDepartmentRepoAsync: IQueryDepartmentRepoAsync
    {

            private readonly AddressBookContext _context;

            public QueryDepartmentRepoAsync(AddressBookContext context)
            {
                _context = context;
            }

            public async Task<Departments?> GetByIdAsync(int id, string userId)
            {
                return await _context.Departments.FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);
            }

            public async Task<List<Departments>> GetAllAsync(string userId)
            {
                return await _context.Departments.Where(d => d.UserId == userId).ToListAsync();
            }
        }
    
}
