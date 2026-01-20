using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Tooth;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.Tooth
{
    public sealed record CreateToothCommandHandler : ICommandHandler<CreateToothCommand, Guid>
    {
        private readonly IMapper _mapper;
        private readonly IDbContext _dbContext;

        public CreateToothCommandHandler(IMapper mapper, IDbContext dbContext)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(CreateToothCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Tooth.
                FirstOrDefaultAsync(x => x.Code == request.Code &&
                    x.Type == request.Type && x.Location == request.Location, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var tooth = _mapper.Map(request, entity);

            await _dbContext.Tooth.AddAsync(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return tooth.Id;
        }
    }
}
