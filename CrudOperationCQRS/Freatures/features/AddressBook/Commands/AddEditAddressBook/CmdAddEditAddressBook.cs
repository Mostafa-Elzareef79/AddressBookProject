using CoreApplication.Enums;
using CoreApplication.features.Auth.Commands.CmdLogin;
using CoreApplication.Interface.AddressBook;
using CoreApplication.Interface.Login;
using CoreApplication.Interface.shared;
using CoreApplication.Models;
using CoreApplication.wrapers;
using MediatR;
using resourses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.AddressBook.Commands.AddEditAddressBook
{
    public class CmdAddEditAddressBook : IRequest<Response<int>>
    {
            public int Id { get; set; }
            public string FullName { get; set; } = null!;
            public int JobId { get; set; }
            public int DepartmentId { get; set; }
            public string MobileNumber { get; set; } = null!;
            public DateTime DateOfBirth { get; set; }
            public string Address { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string Password { get; set; } = null!;
            public string? PhotoUrl { get; set; }
            public string? PhotoName { get; set; }
            public string? UserId { get; set; } 
        
    }
    public class CmdAddEditAddressBookHandler : IRequestHandler<CmdAddEditAddressBook, Response<int>>
    {
        private readonly ICmdAddEditAddressBookAsync _repo;

        public CmdAddEditAddressBookHandler(ICmdAddEditAddressBookAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<int>> Handle(CmdAddEditAddressBook request, CancellationToken cancellationToken)
        {
            try
            {
                var entry = new AddressBookEntry
                {
                    Id = request.Id,
                    FullName = request.FullName,
                    JobId = request.JobId,
                    DepartmentId = request.DepartmentId,
                    MobileNumber = request.MobileNumber,
                    DateOfBirth = request.DateOfBirth,
                    Address = request.Address,
                    Email = request.Email,
                    Password = request.Password,
                    PhotoUrl = request.PhotoUrl,
                    PhotoName = request.PhotoName,
                    UserId = request.UserId
                };

                AddressBookEntry? result;

                if (request.Id == 0)
                {
                    result = await _repo.AddAsync(entry, request.UserId);
                    return new Response<int>(result.Id, HttpStatuses.Status201Created, "ADD SUCCESS");
                }
                else
                {
                    result = await _repo.EditAsync(entry, request.UserId);

                    if (result != null)
                        return new Response<int>(result.Id, HttpStatuses.Status200OK, "UPDATE SUCESS");

                    return new Response<int>(HttpStatuses.Status404NotFound, "NOT FOUND");
                }
            }
            catch (Exception)
            {
                return new Response<int>(HttpStatuses.Status500InternalServerError, SharedResourceMessages.ErrorMsg);
            }
        }
    }
}