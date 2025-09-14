using CoreApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Department
{
    public interface IQueryDepartmentRepoAsync
    {
        Task<Departments?> GetByIdAsync(int id, string userId);
        Task<List<Departments>> GetAllAsync(string userId);
    }
}
