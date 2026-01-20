using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Specialization;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Specialization
{
    public sealed record GetSpecializationQueryHandler : IQueryHandler<GetSpecializationQuery, SpecializationModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetSpecializationQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<SpecializationModel> Handle(GetSpecializationQuery request, CancellationToken cancellationToken)
        {
            var specialization = await _dbContext.Specializations.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<SpecializationModel>(specialization);
        }
    }
}
