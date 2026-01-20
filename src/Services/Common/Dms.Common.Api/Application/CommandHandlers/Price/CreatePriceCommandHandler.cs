using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Price;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.Price
{
    public sealed record CreatePriceCommandHandler : ICommandHandler<CreatePriceCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public CreatePriceCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreatePriceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Prices.
                FirstOrDefaultAsync(x => x.FromDate == request.FromDate &&
                    x.DentalServiceId == request.DentalServiceId, cancellationToken);

            if (entity != null)
                throw new ApplicationException();

            var price = _mapper.Map(request, entity);

            await _dbContext.Prices.AddAsync(price);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return price.Id;
        }
    }
}
