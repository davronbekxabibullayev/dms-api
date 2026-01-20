using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.DentalService;
using Dms.Common.Infrastructure.Persistance;
using System.Data;

namespace Dms.Common.Api.Application.QueryHandlers.DentalService
{
    public sealed record GetDentalServicesQueryHandler : IQueryHandler<GetDentalServicesQuery, IEnumerable<DentalServiceModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetDentalServicesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<IEnumerable<DentalServiceModel>> Handle(GetDentalServicesQuery request, CancellationToken cancellationToken)
        {
            var dentalServiceList = _dbContext.DentalServices.ProjectTo<DentalServiceModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(dentalServiceList);
        }
    }
}
