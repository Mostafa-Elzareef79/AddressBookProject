using CoreApplication.Interface.Logout;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Auth.Commands.Logout
{
    public class CmdLogout : IRequest<Response<bool>>
    {
        public string UserId { get; set; }
    }

    public class CmdLogoutHandler : IRequestHandler<CmdLogout, Response<bool>>
    {
        private readonly ICmdLogoutRepoAsync _logoutRepo;

        public CmdLogoutHandler(ICmdLogoutRepoAsync logoutRepo)
        {
            _logoutRepo = logoutRepo;
        }

        public async Task<Response<bool>> Handle(CmdLogout request, CancellationToken cancellationToken)
        {
            var result = await _logoutRepo.LogoutAsync(request.UserId);

            if (!result)
                return new Response<bool>(false, Enums.HttpStatuses.Status400BadRequest, "Logout failed");

            return new Response<bool>(true, Enums.HttpStatuses.Status200OK, "Logged out successfully");
        }
    }
}

