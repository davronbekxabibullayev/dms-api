using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.DentalServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.DentalServiceGroup
{
    public sealed record CreateDentalServiceGroupCommandHandler : ICommandHandler<CreateDentalServiceGroupCommand, Guid>
    {
        private readonly IMapper _mapper;
        private readonly IDbContext _dbContext;
        public CreateDentalServiceGroupCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(CreateDentalServiceGroupCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.DentalServiceGroups.
                FirstOrDefaultAsync(x => x.DentalServiceId == request.DentalServiceId
                    && x.ServiceGroupId == request.ServiceGroupId, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var dentalServiceGroup = _mapper.Map<Domain.Entities.DentalServiceGroup>(request);

            await _dbContext.DentalServiceGroups.AddAsync(dentalServiceGroup, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return dentalServiceGroup.Id;
        }
    }
}
