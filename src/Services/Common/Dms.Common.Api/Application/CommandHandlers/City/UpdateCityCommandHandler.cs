using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.City;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.City
{
    public sealed record UpdateCityCommandHandler : ICommandHandler<UpdateCityCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public UpdateCityCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateCityCommand command, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Cities.FindAsync(command.Id);

            if (entity == null)
                throw new NotFoundException();

            var city = _mapper.Map(command, entity);

            _dbContext.Cities.Update(city);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return city.Id;
        }
    }
}
