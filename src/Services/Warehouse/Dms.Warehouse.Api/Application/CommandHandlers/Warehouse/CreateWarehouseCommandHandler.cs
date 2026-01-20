using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Warehouse;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Warehouse
{
    public sealed record CreateWarehouseCommandHandler : ICommandHandler<CreateWarehouseCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public CreateWarehouseCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
        {
            var warehouse = await _context.Warehouses
                                          .FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken);

            if (warehouse != null)
            {
                throw new DublicationException("Warehouse");
            }

            var _warehouse = new Domain.Entities.Warehouse
            {
                Name = request.Name,
                NameKa = request.NameKa,
                NameRu = request.NameRu,
                NameUz = request.NameUz,
                Code = request.Code,
            };

            await _context.Warehouses.AddAsync(_warehouse, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return _warehouse.Id;
        }
    }
}
