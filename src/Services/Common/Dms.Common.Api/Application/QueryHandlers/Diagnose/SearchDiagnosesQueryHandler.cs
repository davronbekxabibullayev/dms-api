using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Diagnose;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Dms.Common.Api.Application.QueryHandlers.Diagnose
{
    public sealed record SearchDiagnosesQueryHandler : IQueryHandler<SearchDiagnosesQuery, IEnumerable<DiagnoseModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchDiagnosesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DiagnoseModel>> Handle(SearchDiagnosesQuery request, CancellationToken cancellationToken)
        {
            var name = request.Name.ToLower();

            return await _dbContext.Diagnoses
                .Where(x => x.Name.ToLower().StartsWith(name) ||
                            x.NameUz.ToLower().StartsWith(name) ||
                            x.NameRu.ToLower().StartsWith(name) ||
                            x.NameKa.ToLower().StartsWith(name) ||
                            x.FullCode.ToLower().Contains(name)).ProjectTo<DiagnoseModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}


