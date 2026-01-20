using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.DentalServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.DentalServiceGroup
{
    public sealed record UpdateDentalServiceGroupCommandHandler : ICommandHandler<UpdateDentalServiceGroupCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public UpdateDentalServiceGroupCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateDentalServiceGroupCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.DentalServiceGroups.FindAsync(request.Id, cancellationToken);

            if (entity == null)
                throw new NotFoundException();

            var dentalServiceGroup = _mapper.Map(request, entity);

            _dbContext.DentalServiceGroups.Update(dentalServiceGroup);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return dentalServiceGroup.Id;
        }
    }
}
