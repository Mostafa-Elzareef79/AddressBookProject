using CoreApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Department
{
    public interface IAddEditDepartmentRepoAsync
    {
        Task<int> AddAsync(Departments dept);
        Task<bool> UpdateAsync(Departments dept);

    }
}
