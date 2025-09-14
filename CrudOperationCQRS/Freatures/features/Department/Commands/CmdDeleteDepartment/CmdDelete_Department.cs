using CoreApplication.Enums;
using CoreApplication.Interface.Department;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Department.Commands.CmdDeleteDepartment
{
    public class CmdDelete_Department : IRequest<Response<bool>>
    {
        public int Id { get; set; }      // القسم اللي هيتحذف
        public string? UserId { get; set; }  // علشان كل يوزر يحذف أقسامه بس
    }
    public class CmdDeleteDepartmentHandler : IRequestHandler<CmdDelete_Department, Response<bool>>
    {
        private readonly IDeleteDepartmentRepoAsync _repo;

        public CmdDeleteDepartmentHandler(IDeleteDepartmentRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<bool>> Handle(CmdDelete_Department request, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _repo.DeleteAsync(request.Id, request.UserId);

                if (!deleted)
                    return new Response<bool>(false, HttpStatuses.Status404NotFound, "Department not found or not authorized");

                return new Response<bool>(true, HttpStatuses.Status200OK, "Department deleted successfully");
            }
            catch (Exception ex)
            {
                if (ex.Message == "-3")
                {
                    return new Response<bool>(false, HttpStatuses.Status500InternalServerError, "Cannot delete department with related jobs or entries");
                }
                return new Response<bool>(false, HttpStatuses.Status500InternalServerError, "An error occurred while deleting department");
            }
        }
    }
}

