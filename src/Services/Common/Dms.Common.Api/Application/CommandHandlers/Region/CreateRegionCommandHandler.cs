using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Region;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.Region
{
    public sealed record CreateRegionCommandHandler : ICommandHandler<CreateRegionCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateRegionCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateRegionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Regions.
                FirstOrDefaultAsync(x => x.Code == request.Code && x.CountryId == request.CountryId, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            entity = _mapper.Map(request, entity);

            await _dbContext.Regions.AddAsync(entity, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
