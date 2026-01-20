using Dms.Clinic.Domain.Commands.ClinicAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.ClinicAddress
{
    public sealed record DeleteClinicAddressCommandHandler : ICommandHandler<DeleteClinicAddressCommand, bool>
    {
        private readonly IDbContext _clinicDbContext;
        public DeleteClinicAddressCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<bool> Handle(DeleteClinicAddressCommand reaquest, CancellationToken cancellationToken)
        {
            var clinicAddress = await _clinicDbContext.ClinicAddresses
                                .FirstOrDefaultAsync(a => a.Id == reaquest.Id, cancellationToken);

            if (clinicAddress == null)
            {
                throw new NotFoundException();
            }

            _clinicDbContext.ClinicAddresses.Remove(clinicAddress);
            var check = await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return check > 0;
        }
    }
}
