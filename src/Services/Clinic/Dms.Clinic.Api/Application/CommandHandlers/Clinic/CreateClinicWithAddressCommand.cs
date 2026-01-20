using Dms.Clinic.Domain.Commands.Clinic;
using Dms.Clinic.Domain.Commands.ClinicAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Clinic
{
    public sealed record CreateClinicWithAddressCommandHandler : ICommandHandler<CreateClinicWithAddressCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMediator _mediator;

        public CreateClinicWithAddressCommandHandler(IMediator mediator, IDbContext context)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Guid> Handle(CreateClinicWithAddressCommand request, CancellationToken cancellationToken)
        {
            var clinic = await _context.Clinics.FirstOrDefaultAsync(x => x.MFI == request.Mfi &&
                                                                    x.INN == request.Inn &&
                                                                    x.Name == request.Name &&
                                                                    x.OKED == request.Oked);
            if (clinic != null)
            {
                throw new DublicationException();
            }

            var createClinic = await _mediator.Send(new CreateClinicCommand(request.Name,
                                                                            request.Logo,
                                                                            request.Mfi,
                                                                            request.Oked,
                                                                            request.Okonx,
                                                                            request.Inn,
                                                                            request.ParentId
                                                                            ), cancellationToken);
            if (createClinic != null)
            {
                var clinicAddress = await _mediator.Send(new CreateClinicAddressForModelCommand(createClinic,
                                                                                                request.Address.CityId,
                                                                                                request.Address.AddressLine1,
                                                                                                request.Address.AddressLine2,
                                                                                                request.Address.AddressType));
            }

            return createClinic;
        }
    }
}
