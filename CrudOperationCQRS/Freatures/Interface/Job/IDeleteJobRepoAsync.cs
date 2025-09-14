using CoreApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Job
{
    public interface IDeleteJobRepoAsync
    {
        Task<bool> DeleteAsync(int id, string userId);
    }
}
