using CoreApplication.Enums;
using CoreApplication.features.AddressBook.Commands.AddEditAddressBook;
using CoreApplication.features.Auth.Commands.CmdLogin;
using CoreApplication.Interface.AddressBook;
using CoreApplication.wrapers;
using MediatR;
using resourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.AddressBook.Commands.DeleteAddressBook
{
    public class CmdDeleteAddressBook : IRequest<Response<bool>>
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
    }
    public class CmdDeleteAddressBookHandler : IRequestHandler<CmdDeleteAddressBook, Response<bool>>
    {
        private readonly ICmdDeleteAddressBookAsync _repo;

        public CmdDeleteAddressBookHandler(ICmdDeleteAddressBookAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<bool>> Handle(CmdDeleteAddressBook request, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _repo.DeleteAsync(request.Id, request.UserId);

                if (deleted)
                    return new Response<bool>(true, HttpStatuses.Status200OK, "delted success");

                return new Response<bool>(false, HttpStatuses.Status404NotFound, "error occure");
            }
            catch (Exception)
            {
                return new Response<bool>(false, HttpStatuses.Status500InternalServerError, SharedResourceMessages.ErrorMsg);
            }
        }
    }
}

