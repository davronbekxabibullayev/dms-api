using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.DentalService;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.DentalService
{
    public sealed record UpdateDentalServiceCommandHandler : ICommandHandler<UpdateDentalServiceCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public UpdateDentalServiceCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateDentalServiceCommand request, CancellationToken cancellationToken)
        {
            var entity = _dbContext.DentalServices.Find(request.Id);

            if (entity == null)
                throw new DublicationException();

            var dentalService = _mapper.Map(request, entity);

            _dbContext.DentalServices.Update(dentalService);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return dentalService.Id;
        }
    }
}
