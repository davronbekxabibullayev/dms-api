using Dms.Clinic.Domain.Commands.ClinicAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.ClinicAddress
{
    public class UpdateClinicAddressCommandHandler : ICommandHandler<UpdateClinicAddressCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public UpdateClinicAddressCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<Guid> Handle(UpdateClinicAddressCommand request, CancellationToken cancellationToken)
        {
            var clinicAddress = await _clinicDbContext.ClinicAddresses
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (clinicAddress is null) throw new NotFoundException();

            clinicAddress.Id = request.Id;
            clinicAddress.AddressLine2 = request.AddressLine2;
            clinicAddress.AddressLine1 = request.AddressLine1;
            clinicAddress.ClinicId = request.ClinicId;
            clinicAddress.CityId = request.CityId;

            _clinicDbContext.ClinicAddresses.Update(clinicAddress);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return clinicAddress.Id;
        }
    }
}
