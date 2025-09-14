using CoreApplication.context;
using CoreApplication.Interface.shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Global.Queries.GetDDl
{
    public class GetDDLByKeyQuery : IRequest<List<DDLDto>>
    {
        public string? Key { get; set; }    
        public int? id { get; set; }
        public string? UserId { get; set; }      
    }
    public class GetDDLByKeyHandler : IRequestHandler<GetDDLByKeyQuery, List<DDLDto>>
    {
        private readonly IGetDDLByKeyQueryRepoAsync _repo;

        public GetDDLByKeyHandler(IGetDDLByKeyQueryRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<List<DDLDto>> Handle(GetDDLByKeyQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetDDLAsync(request.Key, request.UserId,request.id);
        }
    }
}
