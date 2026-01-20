using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Tooth;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.Tooth
{
    public sealed record DeleteToothCommandHandler : ICommandHandler<DeleteToothCommand, bool>
    {
        private readonly IDbContext _dbContext;

        public DeleteToothCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> Handle(DeleteToothCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Tooth.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            entity.IsDeleted = true;

            _dbContext.Tooth.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
