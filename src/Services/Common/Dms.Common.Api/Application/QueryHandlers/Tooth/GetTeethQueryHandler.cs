using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Tooth;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Tooth
{
    public sealed record GetTeethQueryHandler : IQueryHandler<GetTeethQuery, ToothModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetTeethQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<ToothModel> Handle(GetTeethQuery request, CancellationToken cancellationToken)
        {
            var teeth = await _dbContext.Tooth.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<ToothModel>(teeth);
        }
    }
}
