
using CoreApplication.Enums;
using CoreApplication.Interface.Login;
using CoreApplication.Interface.shared;
using CoreApplication.wrapers;
using MediatR;
using resourses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Auth.Commands.CmdLogin
{
    public class CmdLogin:IRequest<Response<LoginResponse>>
    {
        [DefaultValue("")]
        public string Email { get; set; }
        [DefaultValue("")]
        public string Password { get; set; }
    }
    public class CmdLoginHandler : IRequestHandler<CmdLogin, Response<LoginResponse>>
    {
        private readonly ICmdLoginRepoAsync _repo;
        private readonly ICryptoService _crypt;
        public CmdLoginHandler(ICmdLoginRepoAsync repo, ICryptoService crypt)
        {
            _repo = repo;
            _crypt = crypt;

        }
        public async Task<Response<LoginResponse>> Handle(CmdLogin request, CancellationToken cancellationToken)
        {
            try
            {
                request.Password = _crypt.Decrypt(request.Password);
            }
            catch
            {
                return new Response<LoginResponse>(HttpStatuses.Status500InternalServerError, SharedResourceMessages.ErrorMsg);
            }

            try
            {
                var userData = await _repo.LoginAsync(request);

                if (userData != null)
                {

                    return new Response<LoginResponse>(userData, HttpStatuses.Status201Created, SharedResourceMessages.Login_successful);
                }
                else
                {
                    return new Response<LoginResponse>(HttpStatuses.Status400BadRequest, SharedResourceMessages.Invalid_username_or_password);
                }
            }
            catch(Exception ex)
            {
                return new Response<LoginResponse>(HttpStatuses.Status500InternalServerError, SharedResourceMessages.ErrorMsg);

            }
        }
    }
}
