using CoreApplication.features.Auth.Commands.CmdRefreshToken;
using CoreApplication.wrapers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.Refresh
{
    public interface ICmdRefreshToken_AccessRepoAsync
    {
        Task<AccessTokenResponse> RefreshAccessTokenAsync(CmdRefreshToken_Access refreshToken);
    }
}

