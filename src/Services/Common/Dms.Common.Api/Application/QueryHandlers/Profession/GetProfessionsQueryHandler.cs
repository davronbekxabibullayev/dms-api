using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Profession;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.Profession
{
    public sealed record GetProfessionsQueryHandler : IQueryHandler<GetProfessionsQuery, IEnumerable<ProfessionModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetProfessionsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<ProfessionModel>> Handle(GetProfessionsQuery request, CancellationToken cancellationToken)
        {
            var professionList = _dbContext.Professions.ProjectTo<ProfessionModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(professionList);
        }
    }
}
