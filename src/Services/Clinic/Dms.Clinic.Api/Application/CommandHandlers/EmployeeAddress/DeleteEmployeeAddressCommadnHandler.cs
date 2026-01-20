using Dms.Clinic.Domain.Commands.EmployeeAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.EmployeeAddress
{
    public class DeleteEmployeeAddressCommadnHandler : ICommandHandler<DeleteEmployeeAddressCommand, bool>
    {
        private readonly IDbContext _clinicDbContext;
        public DeleteEmployeeAddressCommadnHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<bool> Handle(DeleteEmployeeAddressCommand reaquest, CancellationToken cancellationToken)
        {
            var employeeAddress = await _clinicDbContext.EmployeeAddresses
                .FirstOrDefaultAsync(a => a.Id == reaquest.Id, cancellationToken);

            if (employeeAddress is null)
            {
                throw new NotFoundException();
            }

            _clinicDbContext.EmployeeAddresses.Remove(employeeAddress);
            var check = await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return check > 0;
        }
    }
}
