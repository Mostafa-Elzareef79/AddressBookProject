using CoreApplication.Enums;
using CoreApplication.Interface.Department;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Department.Queries.GetDepartmentByIdQuery
{
    public class GetDepartmentById_Query : IRequest<Response<DepartmentDto>>
    {
        public int Id { get; set; }       
        public string? UserId { get; set; }
        public string Descreption { get; set; } = string.Empty;
    }
    public class GetDepartmentByIdHandler : IRequestHandler<GetDepartmentById_Query, Response<DepartmentDto>>
    {
        private readonly IQueryDepartmentRepoAsync _repo;

        public GetDepartmentByIdHandler(IQueryDepartmentRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<DepartmentDto>> Handle(GetDepartmentById_Query request, CancellationToken cancellationToken)
        {
            try
            {
                var dept = await _repo.GetByIdAsync(request.Id, request.UserId);

                if (dept == null)
                    return new Response<DepartmentDto>(HttpStatuses.Status404NotFound, "Department not found or not authorized");

                var dto = new DepartmentDto
                {
                    Id = dept.Id,
                    Name = dept.Name,
                    Descreption= dept.Descreption,
                };

                return new Response<DepartmentDto>(dto, HttpStatuses.Status200OK, "Department fetched successfully");
            }
            catch (Exception)
            {
                return new Response<DepartmentDto>(HttpStatuses.Status500InternalServerError, "An error occurred while fetching department");
            }
        }
    }
}
