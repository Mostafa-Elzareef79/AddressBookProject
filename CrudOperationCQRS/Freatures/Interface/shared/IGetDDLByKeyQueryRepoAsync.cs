using CoreApplication.features.Global.Queries.GetDDl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.shared
{
    public interface IGetDDLByKeyQueryRepoAsync
    {
        Task<List<DDLDto>> GetDDLAsync(string key, string userId,int? id);
    }
}
