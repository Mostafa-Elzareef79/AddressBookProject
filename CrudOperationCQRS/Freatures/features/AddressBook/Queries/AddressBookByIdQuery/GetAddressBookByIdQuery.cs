using CoreApplication.Enums;
using CoreApplication.Interface.AddressBook;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.AddressBook.Queries.AddressBookByIdQuery
{
    public class GetAddressBookByIdQuery : IRequest<Response<AddressBookDto>>
    {
        public int Id { get; set; }
        public string? UserId { get; set; } 
    }
    public class GetAddressBookByIdHandler : IRequestHandler<GetAddressBookByIdQuery, Response<AddressBookDto>>
    {
        private readonly IQueryAddressBookRepoAsync _repo;

        public GetAddressBookByIdHandler(IQueryAddressBookRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<AddressBookDto>> Handle(GetAddressBookByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _repo.GetByIdAsync(request.Id, request.UserId);

                if (entity == null)
                    return new Response<AddressBookDto>(HttpStatuses.Status404NotFound, "Address book entry not found or not authorized");

                var dto = new AddressBookDto
                {
                    Id = entity.Id,
                    FullName = entity.FullName,
                    JobTitle = entity.Job?.Title,
                    DepartmentName = entity.Department?.Name,
                    MobileNumber = entity.MobileNumber,
                    Email = entity.Email,
                    Address = entity.Address,
                    DateOfBirth = entity.DateOfBirth,
                    Age = entity.Age,
                    PhotoName=entity.PhotoName,
                    PhotoUrl=entity.PhotoUrl,
                    JobId=entity.JobId,
                    DepartmentId=entity.DepartmentId,
                    Password= entity.Password,
                
                };

                return new Response<AddressBookDto>(dto, HttpStatuses.Status200OK, "Success");
            }
            catch (Exception)
            {
                return new Response<AddressBookDto>(HttpStatuses.Status500InternalServerError, "An error occurred while fetching data");
            }
        }
    }
}
