using Dms.Clinic.Domain.Commands.PatientAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.PatientAddress
{
    public sealed record CreatePatientAddressCommandHandler : ICommandHandler<CreatePatientAddressCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public CreatePatientAddressCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<Guid> Handle(CreatePatientAddressCommand request, CancellationToken cancellationToken)
        {
            var patientAdresss = await _clinicDbContext.PatientAddresses
                .FirstOrDefaultAsync(a => a.PatientId == request.PatientId &&
                    a.AddressLine1 == request.AddressLine1 && a.CityId == request.CityId, cancellationToken);

            if (patientAdresss is not null) throw new AlreadyExistException();

            patientAdresss = new Domain.Entities.PatientAddress
            {
                CityId = request.CityId,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                AddressType = request.AddressType,
                PatientId = request.PatientId
            };

            patientAdresss.IsActive = true;
            await _clinicDbContext.PatientAddresses.AddAsync(patientAdresss, cancellationToken);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return patientAdresss.Id;
        }
    }
}
