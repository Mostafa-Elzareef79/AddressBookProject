using CoreApplication.features.Auth.Commands.CmdRegister;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Register
{
    public interface ICmdRegisterRepoAsync
    {
        Task<int> RegisterAsync(CmdRegister user);
    }
}
