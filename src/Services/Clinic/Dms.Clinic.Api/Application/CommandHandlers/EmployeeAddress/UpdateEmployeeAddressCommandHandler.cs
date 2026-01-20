using Dms.Clinic.Domain.Commands.EmployeeAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.EmployeeAddress
{
    public sealed record UpdateEmployeeEmployeeCommandHandler : ICommandHandler<UpdateEmployeeAddressCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public UpdateEmployeeEmployeeCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<Guid> Handle(UpdateEmployeeAddressCommand request, CancellationToken cancellationToken)
        {
            var employeeAdress = await _clinicDbContext.EmployeeAddresses
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (employeeAdress is null) throw new NotFoundException();

            employeeAdress.AddressLine1 = request.AddressLine1;
            employeeAdress.AddressLine2 = request.AddressLine2;
            employeeAdress.AddressType = request.AddressType;
            employeeAdress.EmployeeId = request.EmployeeId;
            employeeAdress.CityId = request.CityId;

            _clinicDbContext.EmployeeAddresses.Update(employeeAdress);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return employeeAdress.Id;
        }
    }
}
