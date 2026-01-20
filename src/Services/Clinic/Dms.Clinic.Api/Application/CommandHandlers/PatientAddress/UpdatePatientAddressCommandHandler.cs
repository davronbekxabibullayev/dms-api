using Dms.Clinic.Domain.Commands.PatientAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.PatientAddress
{
    public sealed record UpdatePatientAddressCommandHandler : ICommandHandler<UpdatPatientAddressCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public UpdatePatientAddressCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<Guid> Handle(UpdatPatientAddressCommand request, CancellationToken cancellationToken)
        {
            var patientAddress = await _clinicDbContext.PatientAddresses
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (patientAddress is null)
            {
                throw new NotFoundException();
            }

            patientAddress.AddressLine1 = request.AddressLine1;
            patientAddress.AddressLine2 = request.AddressLine2;
            patientAddress.AddressType = request.AddressType;
            patientAddress.PatientId = request.PatientId;
            patientAddress.CityId = request.CityId;

            await _clinicDbContext.PatientAddresses.AddAsync(patientAddress, cancellationToken);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return patientAddress.Id;
        }
    }
}
