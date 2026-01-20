using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.DentalService;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.DentalService
{
    public sealed record SearchCodeDentalServiceQueryHandler : IQueryHandler<SearchCodeDentalServiceQuery, DentalServiceModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeDentalServiceQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<DentalServiceModel> Handle(SearchCodeDentalServiceQuery request, CancellationToken cancellationToken)
        {
            var DentalService = await _dbContext.DentalServices.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<DentalServiceModel>(DentalService);
        }
    }
}
