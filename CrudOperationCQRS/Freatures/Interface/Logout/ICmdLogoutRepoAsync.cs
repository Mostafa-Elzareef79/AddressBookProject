using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Logout
{
    public interface ICmdLogoutRepoAsync
    {
        Task<bool> LogoutAsync(string userId);
    }
}
