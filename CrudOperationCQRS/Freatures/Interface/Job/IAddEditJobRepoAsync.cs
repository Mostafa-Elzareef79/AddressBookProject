using CoreApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Job
{
    public interface IAddEditJobRepoAsync
    {
        Task<int> AddAsync(Jobs job, string userId);
        Task<bool> UpdateAsync(Jobs job, string userId);

    }
}
