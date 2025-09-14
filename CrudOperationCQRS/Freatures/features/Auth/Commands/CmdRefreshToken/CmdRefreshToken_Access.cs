
using CoreApplication.Interface.Refresh;
using CoreApplication.wrapers;
using MediatR;
using resourses;
using System.Threading;
using System.Threading.Tasks;

namespace CoreApplication.features.Auth.Commands.CmdRefreshToken
{
    public class CmdRefreshToken_Access : IRequest<Response<AccessTokenResponse>>
    {
        public string RefreshToken { get; set; } = string.Empty;
        public string UserId { get; set; } 
    }

    public class CmdRefreshToken_AccessHandler
        : IRequestHandler<CmdRefreshToken_Access, Response<AccessTokenResponse>>
    {
        private readonly ICmdRefreshToken_AccessRepoAsync _refreshTokenRepo;

        public CmdRefreshToken_AccessHandler(ICmdRefreshToken_AccessRepoAsync refreshTokenRepo)
        {
            _refreshTokenRepo = refreshTokenRepo;
        }

        public async Task<Response<AccessTokenResponse>> Handle(CmdRefreshToken_Access request, CancellationToken cancellationToken)
        {
            try
            {

                var response = await _refreshTokenRepo.RefreshAccessTokenAsync(request);
                if(response == null)
                    return new wrapers.Response<AccessTokenResponse>(Enums.HttpStatuses.Status400BadRequest, SharedResourceMessages.ErrorMsg);

                return new wrapers.Response<AccessTokenResponse>(response, Enums.HttpStatuses.Status201Created);
            }
            catch
            {
                return new wrapers.Response<AccessTokenResponse>( Enums.HttpStatuses.Status400BadRequest ,SharedResourceMessages.ErrorMsg);
            }
        }
    }
}
