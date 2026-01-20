using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Country;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.Country
{
    public sealed record CreateCountryCommandHandler : ICommandHandler<CreateCountryCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateCountryCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateCountryCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Countries.
                FirstOrDefaultAsync(x => x.Name == request.Name && x.Code == request.Code, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var country = _mapper.Map(request, entity);

            await _dbContext.Countries.AddAsync(country, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return country.Id;
        }
    }
}
