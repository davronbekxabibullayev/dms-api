using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Country;
using Dms.Common.Domain.Commands.RestrictionReason;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.RestrictionReason
{
    public sealed record CreateRestrictionReasonCommandHandler : ICommandHandler<CreateRestrictionReasonCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateRestrictionReasonCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateRestrictionReasonCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.RestrictionReasons.
                FirstOrDefaultAsync(x => x.NameRu == request.NameRu && x.Code == request.Code, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var reason = _mapper.Map(request, entity);

            await _dbContext.RestrictionReasons.AddAsync(reason, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return reason.Id;
        }
    }
}
