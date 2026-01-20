using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.ServiceCategory
{
    public sealed record UpdateServiceCategoryCommandHandler : ICommandHandler<UpdateServiceCategoryCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public UpdateServiceCategoryCommandHandler(IMapper mapper, IDbContext dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateServiceCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = _dbContext.ServiceCategories.Find(request.Id) ?? throw new NotFoundException();

            var serviceCategory = _mapper.Map(request, entity);

            _dbContext.ServiceCategories.Update(serviceCategory);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return serviceCategory.Id;
        }
    }
}
