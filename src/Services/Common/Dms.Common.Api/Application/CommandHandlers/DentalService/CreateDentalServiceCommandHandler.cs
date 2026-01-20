using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.DentalService;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.DentalService
{
    public sealed record CreateDentalServiceCommandHandler : ICommandHandler<CreateDentalServiceCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public CreateDentalServiceCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateDentalServiceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.DentalServices.
                FirstOrDefaultAsync(x => x.Name == request.Name &&
                    x.Code == request.Code && x.ServiceCategoryId == request.ServiceCategoryId, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var dentalService = _mapper.Map<Domain.Entities.DentalService>(request);

            await _dbContext.DentalServices.AddAsync(dentalService, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return dentalService.Id;
        }
    }
}
