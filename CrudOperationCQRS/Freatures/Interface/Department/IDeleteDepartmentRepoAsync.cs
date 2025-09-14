using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Department
{
    public interface IDeleteDepartmentRepoAsync
    {
        Task<bool> DeleteAsync(int id, string userId);

    }
}
