
using CoreApplication.Interface.Register;
using CoreApplication.wrapers;
using MediatR;
using resourses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Auth.Commands.CmdRegister
{
    public class CmdRegister : IRequest<Response<int>>
    {
        [DefaultValue("")]
        public string Username { get; set; }
        [DefaultValue("")]
        public string PhoneNumber { get; set; }

        [DefaultValue("")]

        public string Email { get; set; }
        [DefaultValue("")]

        public string Password { get; set; }
    }
        public class CmdRegisterHandler : IRequestHandler<CmdRegister, Response<int>>
        {
            private readonly ICmdRegisterRepoAsync _repo;

            public CmdRegisterHandler(ICmdRegisterRepoAsync repo)
            {
                _repo = repo;
            }

            public async Task<wrapers.Response<int>> Handle(CmdRegister request, CancellationToken cancellationToken)
            {
                try
                {
                    var result = await _repo.RegisterAsync(request);
                    return new Response<int>(result,Enums.HttpStatuses.Status200OK, SharedResourceMessages.Registration_successful);
                }
                catch (Exception ex)
                {
                    return new Response<int>(Enums.HttpStatuses.Status400BadRequest, SharedResourceMessages.unExpectedError);
                }
            }
        }
    }

