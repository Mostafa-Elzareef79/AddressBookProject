using CoreApplication.Enums;
using CoreApplication.Interface.Department;
using CoreApplication.Models;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Department.Commands.CmdAddEditDepartment
{
    public class CmdAddEdit_Department : IRequest<Response<int>>
    {
        public int Id { get; set; }       // 0 = Add, >0 = Edit
        public string Name { get; set; } = string.Empty;
        public string? UserId { get; set; }
        public string Descreption { get; set; } = string.Empty;
    }
    public class CmdAddEditDepartmentHandler : IRequestHandler<CmdAddEdit_Department, Response<int>>
    {
        private readonly IAddEditDepartmentRepoAsync _repo;

        public CmdAddEditDepartmentHandler(IAddEditDepartmentRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<int>> Handle(CmdAddEdit_Department request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.Id == 0)
                {
                    // Add
                    var dept = new Departments
                    {
                        Name = request.Name,
                        UserId = request.UserId,
                        Descreption=request.Descreption,
                    };

                    var id = await _repo.AddAsync(dept);
                    return new Response<int>(id, HttpStatuses.Status201Created, "Department created successfully");
                }
                else
                {
                    // Edit
                    var dept = new Departments
                    {
                        Id = request.Id,
                        Name = request.Name,
                        UserId = request.UserId,
                        Descreption=request.Descreption
                    };

                    var updated = await _repo.UpdateAsync(dept);
                    if (!updated)
                        return new Response<int>(HttpStatuses.Status404NotFound, "Department not found or not authorized");

                    return new Response<int>(dept.Id, HttpStatuses.Status200OK, "Department updated successfully");
                }
            }
            catch (Exception)
            {
                return new Response<int>(HttpStatuses.Status500InternalServerError, "An error occurred while saving department");
            }
        }
    }

}
