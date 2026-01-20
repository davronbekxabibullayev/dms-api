using Dms.Clinic.Domain.Commands.PatientAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.PatientAddress
{
    public class DeletePatientAddressCommadnHandler : ICommandHandler<DeletePatientAddressCommand, bool>
    {
        private readonly IDbContext _clinicDbContext;
        public DeletePatientAddressCommadnHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<bool> Handle(DeletePatientAddressCommand request, CancellationToken cancellationToken)
        {
            var patientAddress = await _clinicDbContext.PatientAddresses
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (patientAddress is null)
            {
                throw new NotFoundException();
            }


            _clinicDbContext.PatientAddresses.Remove(patientAddress);
            var check = await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return check > 0;
        }
    }
}
