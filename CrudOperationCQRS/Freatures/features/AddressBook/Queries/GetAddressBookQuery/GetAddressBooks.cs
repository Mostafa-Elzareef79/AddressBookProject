using CoreApplication.context;
using CoreApplication.Enums;
using CoreApplication.Interface.AddressBook;
using CoreApplication.wrapers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using resourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.AddressBook.Queries.GetAddressBookQuery
{
    public class GetAddressBooks : IRequest<Response<List<SearchAddressBooksData>>>
    {
        public string? FullName { get; set; }
        public int? JobId { get; set; }
        public int? DepartmentId { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirthFrom { get; set; }
        public DateTime? DateOfBirthTo { get; set; }
        public string? UserId { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }
    public class GetAddressBooksHandler : IRequestHandler<GetAddressBooks, Response<List<SearchAddressBooksData>>>
    {
        private readonly IQueryAddressBookRepoAsync _repo;

        public GetAddressBooksHandler(IQueryAddressBookRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<List<SearchAddressBooksData>>> Handle(GetAddressBooks request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.SearchAsync(
                    request.FullName,
                    request.JobId,
                    request.DepartmentId,
                    request.MobileNumber,
                    request.Email,
                    request.Address,
                    request.DateOfBirthFrom,
                    request.DateOfBirthTo,
                    request.UserId,
                    request.Page,
                    request.PageSize
                );

                return new Response<List<SearchAddressBooksData>>(data, HttpStatuses.Status200OK, "Fetched successfully.");
            }
            catch (Exception)
            {
                return new Response<List<SearchAddressBooksData>>(HttpStatuses.Status500InternalServerError, SharedResourceMessages.ErrorMsg);
            }
        }
    }
}