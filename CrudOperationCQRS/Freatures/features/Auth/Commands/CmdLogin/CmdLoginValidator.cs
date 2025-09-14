using ClassLibrary1;
using FluentValidation;
using Microsoft.Extensions.Localization;
using resourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Auth.Commands.CmdLogin
{
    public class CmdLoginValidator:AbstractValidator<CmdLogin>
    {
        private readonly IStringLocalizer<SharedResource> localizer;
        public CmdLoginValidator(IStringLocalizer<SharedResource> localizer)
        {
            this.localizer = localizer;

            RuleFor(x => x.Email).NotNull().NotEmpty().WithMessage(localizer[SharedResourceMessages.EmailReq]);
            RuleFor(x => x.Password).NotNull().NotEmpty().WithMessage(localizer[SharedResourceMessages.PasswordReq]);







        }
      
    }
}
