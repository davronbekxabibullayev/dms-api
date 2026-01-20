using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.ServiceGroup
{
    public sealed record UpdateServiceGroupCommandHandler : ICommandHandler<UpdateServiceGroupCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public UpdateServiceGroupCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(UpdateServiceGroupCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.ServiceGroups.FindAsync(request.Model.Id);

            if (entity == null)
                throw new NotFoundException();

            entity.Code = request.Model.Code;
            entity.Name = request.Model.Name;
            entity.NameKa = request.Model.NameKa;
            entity.NameRu = request.Model.NameRu;
            entity.NameUz = request.Model.NameUz;

            _dbContext.ServiceGroups.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var forDelete = _dbContext.DentalServiceGroups
                .Where(w => w.ServiceGroupId == entity.Id)
                .AsNoTracking()
                .ToArray();

            _dbContext.DentalServiceGroups.RemoveRange(forDelete);
            await _dbContext.SaveChangesAsync(cancellationToken);

            foreach (var item in request.Model.DentalServiceIds)
            {
                _dbContext.DentalServiceGroups.Add(new Domain.Entities.DentalServiceGroup { DentalServiceId = item, ServiceGroupId = item });
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }

        //public async Task<Guid> Handle(UpdateServiceGroupCommand request, CancellationToken cancellationToken)
        //{
        //    var entity = await _dbContext.ServiceGroups.FindAsync(request.Id, cancellationToken);

        //    if (entity == null)
        //        throw new NotFoundException();

        //    entity.Code = request.Model.Code;
        //    entity.Name = request.Model.Name;
        //    entity.NameKa = request.Model.NameKa;
        //    entity.NameRu = request.Model.NameRu;
        //    entity.NameUz = request.Model.NameUz;

        //    var strategy = _dbContext.Database.CreateExecutionStrategy();

        //    var result = await strategy.ExecuteAsync<Guid>(async (x) =>
        //    {
        //        var transaction = await _dbContext.Database.BeginTransactionAsync();
        //        try
        //        {

        //            _dbContext.ServiceGroups.Update(entity);
        //            await _dbContext.SaveChangesAsync(cancellationToken);

        //            var forDelete = _dbContext.DentalServiceGroups
        //                .Where(w => w.ServiceGroupId == entity.Id)
        //                .AsNoTracking()
        //                .ToArray();

        //            _dbContext.DentalServiceGroups.RemoveRange(forDelete);
        //            await _dbContext.SaveChangesAsync(cancellationToken);

        //            foreach (var item in request.Model.DentalServiceIds)
        //            {
        //                _dbContext.DentalServiceGroups.Add(new Domain.Entities.DentalServiceGroup { DentalServiceId = item, ServiceGroupId = serviceGroup.Id });
        //            }
        //            await _dbContext.SaveChangesAsync(cancellationToken);


        //            await transaction.CommitAsync();
        //            return entity.Id;
        //        }
        //        catch
        //        {
        //            await transaction.RollbackAsync();
        //            return Guid.Empty;
        //        }
        //    });


        //    return result;

        //}
    }
}
