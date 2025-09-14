using CoreApplication.Enums;
using CoreApplication.Interface.Job;
using CoreApplication.wrapers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Job.Commands.CmdDeleteJob
{
    public class CmdDelete_Job : IRequest<Response<bool>>
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
    }
    public class CmdDeleteJobHandler : IRequestHandler<CmdDelete_Job, Response<bool>>
    {
        private readonly IDeleteJobRepoAsync _repo;

        public CmdDeleteJobHandler(IDeleteJobRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<bool>> Handle(CmdDelete_Job request, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _repo.DeleteAsync(request.Id, request.UserId);

                if (!deleted)
                    return new Response<bool>(false, HttpStatuses.Status404NotFound, "Job not found or not authorized");

                return new Response<bool>(true, HttpStatuses.Status200OK, "Job deleted successfully");
            }
            catch (Exception)
            {
                return new Response<bool>(false, HttpStatuses.Status500InternalServerError, "An error occurred while deleting job");
            }
        }
    }
}
