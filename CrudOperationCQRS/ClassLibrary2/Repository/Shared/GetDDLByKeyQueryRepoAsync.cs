using CoreApplication.context;
using CoreApplication.features.Global.Queries.GetDDl;
using CoreApplication.Interface.shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.Shared
{

    public class GetDDLByKeyQueryRepoAsync : IGetDDLByKeyQueryRepoAsync
    {
        private readonly AddressBookContext _context;

        public GetDDLByKeyQueryRepoAsync(AddressBookContext context)
        {
            _context = context;
        }

        public async Task<List<DDLDto>> GetDDLAsync(string key, string userId, int? id = null)
        {
            switch (key.ToLower())
            {
                case "departments":
                    return await _context.Departments
                        .Where(d => d.UserId == userId)
                        .Select(d => new DDLDto { Id = d.Id, Name = d.Name })
                        .ToListAsync();

                case "jobs":
                    var jobsQuery = _context.Jobs
                        .Where(j => j.UserId == userId);

                    if (id.HasValue)
                    {
                        jobsQuery = jobsQuery.Where(j => j.DepartmentId == id.Value);
                    }

                    return await jobsQuery
                        .Select(j => new DDLDto { Id = j.Id, Name = j.Title })
                        .ToListAsync();

                default:
                    return new List<DDLDto>();
            }
        }

    }
}
