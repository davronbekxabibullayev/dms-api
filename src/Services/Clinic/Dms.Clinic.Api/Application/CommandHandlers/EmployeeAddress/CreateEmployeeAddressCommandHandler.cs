using Dms.Clinic.Domain.Commands.EmployeeAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.EmployeeAddress
{
    public sealed record CreateEmployeeEmployeeCommandHandler : ICommandHandler<CreateEmployeeAddressCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public CreateEmployeeEmployeeCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<Guid> Handle(CreateEmployeeAddressCommand request, CancellationToken cancellationToken)
        {
            var employeeAddress = await _clinicDbContext.EmployeeAddresses
                .FirstOrDefaultAsync(a => a.EmployeeId == request.EmployeeId &&
                    a.AddressLine1 == request.AddressLine1 &&
                    a.CityId == request.CityId, cancellationToken);

            if (employeeAddress is not null) throw new AlreadyExistException();

            var _employeeAddress = new Domain.Entities.EmployeeAddress()
            {
                EmployeeId = request.EmployeeId,
                CityId = request.CityId,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                AddressType = request.AddressType
            };

            await _clinicDbContext.EmployeeAddresses.AddAsync(_employeeAddress, cancellationToken);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);


            return _employeeAddress.Id;
        }
    }
}
