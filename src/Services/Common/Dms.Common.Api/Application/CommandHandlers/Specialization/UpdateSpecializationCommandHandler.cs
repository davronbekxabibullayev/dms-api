using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Specialization;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.Specialization
{
    public sealed record UpdateSpecializationCommandHandler : ICommandHandler<UpdateSpecializationCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public UpdateSpecializationCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateSpecializationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Specializations.FindAsync(request.Id);

            if (entity == null)
                throw new NotFoundException();

            var specialization = _mapper.Map(request, entity);

            _dbContext.Specializations.Update(specialization);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return specialization.Id;
        }
    }
}
