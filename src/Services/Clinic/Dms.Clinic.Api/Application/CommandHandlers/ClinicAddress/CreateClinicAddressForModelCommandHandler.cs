using Dms.Clinic.Domain.Commands.ClinicAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.ClinicAddress
{
    public sealed record CreateClinicAddressForModelCommandHandler : ICommandHandler<CreateClinicAddressForModelCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public CreateClinicAddressForModelCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<Guid> Handle(CreateClinicAddressForModelCommand request, CancellationToken cancellationToken)
        {
            var clinicAddress = await _clinicDbContext.ClinicAddresses
                .FirstOrDefaultAsync(x => x.ClinicId == request.ClinicId
                && x.CityId == request.CityId
                && x.AddressLine1 == request.AddressLine1, cancellationToken);

            if (clinicAddress is not null) throw new AlreadyExistException();

            clinicAddress = new Domain.Entities.ClinicAddress()
            {
                ClinicId = request.ClinicId,
                CityId = request.CityId,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                AddressType = request.AddressType
            };

            await _clinicDbContext.ClinicAddresses.AddAsync(clinicAddress, cancellationToken);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return clinicAddress.Id;
        }
    }
}
