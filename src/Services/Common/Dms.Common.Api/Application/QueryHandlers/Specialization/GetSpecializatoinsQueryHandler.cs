using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Specialization;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.Specialization
{
    public sealed record GetSpecializationsQueryHandler : IQueryHandler<GetSpecializationsQuery, IEnumerable<SpecializationModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetSpecializationsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<SpecializationModel>> Handle(GetSpecializationsQuery request, CancellationToken cancellationToken)
        {
            var specializationList = _dbContext.Specializations.ProjectTo<SpecializationModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(specializationList);
        }
    }
}
