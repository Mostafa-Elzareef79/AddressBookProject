using CoreApplication.Enums;
using CoreApplication.Interface.Job;
using CoreApplication.Models;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Job.Commands.CmdAddEditJob
{
    public class CmdAddEdit_Job : IRequest<Response<int>>
    {
        public int Id { get; set; }        // 0 = Add, >0 = Edit
        public string Title { get; set; } = string.Empty;
        public string Descreption { get; set; } = string.Empty;
        public int DepartmentId { get; set; } 
        public string? UserId { get; set; }
    }
    public class CmdAddEditJobHandler : IRequestHandler<CmdAddEdit_Job, Response<int>>
    {
        private readonly IAddEditJobRepoAsync _repo;

        public CmdAddEditJobHandler(IAddEditJobRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<int>> Handle(CmdAddEdit_Job request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.Id == 0)
                {
                    var job = new Jobs
                    {
                        Title = request.Title,
                        UserId = request.UserId,
                        Descreption = request.Descreption,
                        DepartmentId=request.DepartmentId

                    };

                    var id = await _repo.AddAsync(job, request.UserId);
                    return new Response<int>(id, HttpStatuses.Status201Created, "Job created successfully");
                }
                else
                {
                    var job = new Jobs
                    {
                        Id = request.Id,
                        Title = request.Title,
                        UserId = request.UserId,
                        Descreption = request.Descreption,
                        DepartmentId = request.DepartmentId
                    };

                    var updated = await _repo.UpdateAsync(job, request.UserId);
                    if (!updated)
                        return new Response<int>(HttpStatuses.Status404NotFound, "Job not found or not authorized");

                    return new Response<int>(job.Id, HttpStatuses.Status200OK, "Job updated successfully");
                }
            }
            catch (Exception)
            {
                return new Response<int>(HttpStatuses.Status500InternalServerError, "An error occurred while saving job");
            }
        }
    }
}
