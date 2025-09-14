using CoreApplication.Enums;
using CoreApplication.Interface.Job;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Job.Queries.GetByIdJobQuery
{
    public class GetJobByIdQuery : IRequest<Response<JobDto>>
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
    }
    public class GetJobByIdHandler : IRequestHandler<GetJobByIdQuery, Response<JobDto>>
    {
        private readonly IQueryJobRepoAsync _repo;

        public GetJobByIdHandler(IQueryJobRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<JobDto>> Handle(GetJobByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var job = await _repo.GetByIdAsync(request.Id, request.UserId);

                if (job == null)
                    return new Response<JobDto>(HttpStatuses.Status404NotFound, "Job not found or not authorized");

                var dto = new JobDto
                {
                    Id = job.Id,
                    Title = job.Title,
                    Descreption = job.Descreption,
                    DepartmentId = job.DepartmentId,
                    DepartmentName=job.Department.Name
                };

                return new Response<JobDto>(dto, HttpStatuses.Status200OK, "Job fetched successfully");
            }
            catch (Exception)
            {
                return new Response<JobDto>(HttpStatuses.Status500InternalServerError, "An error occurred while fetching job");
            }
        }
    }
}
