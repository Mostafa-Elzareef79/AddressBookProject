using CoreApplication.features.Auth.Commands.CmdLogin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Login
{
    public interface  ICmdLoginRepoAsync
    {
        Task<LoginResponse> LoginAsync(CmdLogin data);
    }
}
