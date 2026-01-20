using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.ServiceCategory
{
    public sealed record CreateServiceCategoryCommandHandler : ICommandHandler<CreateServiceCategoryCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateServiceCategoryCommandHandler(IMapper mapper, IDbContext dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateServiceCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.ServiceCategories.FirstOrDefaultAsync(x => x.Name == request.Name && x.Code == x.Code);

            if (entity != null)
                throw new DublicationException();

            var serviceCategory = _mapper.Map(request, entity);

            await _dbContext.ServiceCategories.AddAsync(serviceCategory, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return serviceCategory.Id;
        }
    }
}
