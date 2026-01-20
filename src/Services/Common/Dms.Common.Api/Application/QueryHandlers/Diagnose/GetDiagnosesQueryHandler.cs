using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Diagnose;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.Diagnose
{
    public sealed record GetDiagnosesQueryHandler : IQueryHandler<GetDiagnosesQuery, IEnumerable<DiagnoseModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetDiagnosesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<DiagnoseModel>> Handle(GetDiagnosesQuery request, CancellationToken cancellationToken)
        {
            var diagnoseList = _dbContext.Diagnoses.ProjectTo<DiagnoseModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(diagnoseList);
        }
    }
}
