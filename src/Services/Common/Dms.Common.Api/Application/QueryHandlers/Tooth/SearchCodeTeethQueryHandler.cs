using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Tooth;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Teeth
{
    public sealed record SearchCodeTeethQueryHandler : IQueryHandler<SearchCodeTeethQuery, ToothModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeTeethQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<ToothModel> Handle(SearchCodeTeethQuery request, CancellationToken cancellationToken)
        {
            var teeth = await _dbContext.Tooth.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<ToothModel>(teeth);
        }
    }
}
