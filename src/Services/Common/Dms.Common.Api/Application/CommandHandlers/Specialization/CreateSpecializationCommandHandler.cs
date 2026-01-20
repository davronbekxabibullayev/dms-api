using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Specialization;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.Specialization
{
    public sealed record CreateSpecializationCommandHandler : ICommandHandler<CreateSpecializationCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateSpecializationCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateSpecializationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Specializations
                .FirstOrDefaultAsync(x => x.Name == request.Name &&
                    x.Code == x.Code && x.ProfessionId == request.ProfessionId, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var profession = _mapper.Map(request, entity);

            await _dbContext.Specializations.AddAsync(profession);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return profession.Id;
        }
    }
}
