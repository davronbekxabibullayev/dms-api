using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.ServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.ServiceGroup
{
    public sealed record DeleteServiceGroupCommandHandler : ICommandHandler<DeleteServiceGroupCommand, bool>
    {
        private readonly IDbContext _dbContext;

        public DeleteServiceGroupCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Handle(DeleteServiceGroupCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.ServiceGroups.FindAsync(request.Id) ?? throw new NotFoundException();

            entity.IsDeleted = true;

            _dbContext.ServiceGroups.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
