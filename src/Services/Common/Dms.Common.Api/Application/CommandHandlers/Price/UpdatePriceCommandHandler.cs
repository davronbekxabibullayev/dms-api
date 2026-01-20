using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Price;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.CommandHandlers.Price
{
    public sealed record UpdatePriceCommandHandler : ICommandHandler<UpdatePriceCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public UpdatePriceCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdatePriceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Prices.FindAsync(request.Id, cancellationToken);

            var price = _mapper.Map(request, entity);

            _dbContext.Prices.Update(price);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return price.Id;
        }
    }
}
