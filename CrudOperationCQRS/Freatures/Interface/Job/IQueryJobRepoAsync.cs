using CoreApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Job
{
    public interface IQueryJobRepoAsync
    {
        Task<Jobs?> GetByIdAsync(int id, string userId);
        Task<List<Jobs>> GetAllAsync(string userId);
    }
}
