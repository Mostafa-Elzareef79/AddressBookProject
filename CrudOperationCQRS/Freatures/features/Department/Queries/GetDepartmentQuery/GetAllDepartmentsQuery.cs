using CoreApplication.Enums;
using CoreApplication.Interface.Department;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Department.Queries.GetDepartmentQuery
{
    public class GetAllDepartmentsQuery : IRequest<Response<List<DepartmentDto>>>
    {
        public string? UserId { get; set; } 
    }
    public class GetAllDepartmentsHandler : IRequestHandler<GetAllDepartmentsQuery, Response<List<DepartmentDto>>>
    {
        private readonly IQueryDepartmentRepoAsync _repo;

        public GetAllDepartmentsHandler(IQueryDepartmentRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<List<DepartmentDto>>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var departments = await _repo.GetAllAsync(request.UserId);

                var result = departments
                    .Select(d => new DepartmentDto
                    {
                        Id = d.Id,
                        Name = d.Name,
                        Descreption=d.Descreption
                    })
                    .ToList();

                return new Response<List<DepartmentDto>>(result, HttpStatuses.Status200OK, "Departments fetched successfully");
            }
            catch (Exception)
            {
                return new Response<List<DepartmentDto>>(HttpStatuses.Status500InternalServerError, "An error occurred while fetching departments");
            }
        }
    }

}
