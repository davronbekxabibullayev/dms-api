using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.ServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.ServiceGroup
{
    public sealed record CreateServiceGroupCommandHandler : ICommandHandler<CreateServiceGroupCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateServiceGroupCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateServiceGroupCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.ServiceGroups.
                FirstOrDefaultAsync(x => x.Name == request.Model.Name && x.Code == request.Model.Code, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var serviceGroup = new Domain.Entities.ServiceGroup
            {
                Code = request.Model.Code,
                Name = request.Model.Name,
                NameKa = request.Model.NameKa,
                NameRu = request.Model.NameRu,
                NameUz = request.Model.NameUz
            };

            foreach (var item in request.Model.DentalServiceIds)
            {
                serviceGroup.DentalServiceGroups.Add(new Domain.Entities.DentalServiceGroup { DentalServiceId = item });
            }

            await _dbContext.ServiceGroups.AddAsync(serviceGroup, cancellationToken);
            await _dbContext.SaveChangesAsync();

            return serviceGroup.Id;
        }
    }
}
