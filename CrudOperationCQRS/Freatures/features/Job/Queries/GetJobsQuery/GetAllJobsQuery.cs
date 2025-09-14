using CoreApplication.Enums;
using CoreApplication.Interface.Job;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Job.Queries.GetJobsQuery
{
    public class GetAllJobsQuery : IRequest<Response<List<JobDto>>>
    {
        public string? UserId { get; set; }
    }
    public class GetAllJobsHandler : IRequestHandler<GetAllJobsQuery, Response<List<JobDto>>>
    {
        private readonly IQueryJobRepoAsync _repo;

        public GetAllJobsHandler(IQueryJobRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<List<JobDto>>> Handle(GetAllJobsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var jobs = await _repo.GetAllAsync(request.UserId);

                var result = jobs.Select(j => new JobDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    Descreption = j.Descreption,
                    DepartmentId = j.DepartmentId,
                    DepartmentName=j.Department.Name,
                }).ToList();

                return new Response<List<JobDto>>(result, HttpStatuses.Status200OK, "Jobs fetched successfully");
            }
            catch (Exception)
            {
                return new Response<List<JobDto>>(HttpStatuses.Status500InternalServerError, "An error occurred while fetching jobs");
            }
        }
    }


}
