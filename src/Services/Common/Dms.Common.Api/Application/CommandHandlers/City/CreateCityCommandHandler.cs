using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.City;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.City
{
    public sealed record CreateCityCommandHandler : ICommandHandler<CreateCityCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateCityCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateCityCommand command, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Cities.FirstOrDefaultAsync(x => x.Name == command.Name && x.Code == command.Code, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var city = _mapper.Map<Domain.Entities.City>(command);

            await _dbContext.Cities.AddAsync(city, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return city.Id;
        }
    }
}
