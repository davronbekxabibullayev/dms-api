using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.DentalService;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.DentalService
{
    public sealed record GetDentalServicesTableQueryHandler : IQueryHandler<GetDentalServicesTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetDentalServicesTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetDentalServicesTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.DentalServices
                .AsQueryable()
                .Include(x => x.ServiceCategory)
                .Include(i => i.DentalServicePrices)
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var dentalServices = _mapper.Map<IEnumerable<DentalServiceModel>>(queryResult);

            return Task.FromResult(new TableDataResult(dentalServices, total));
        }
    }
}
