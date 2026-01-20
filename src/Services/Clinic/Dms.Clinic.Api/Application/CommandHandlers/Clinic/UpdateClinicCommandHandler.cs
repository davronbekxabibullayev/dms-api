using Dms.Clinic.Domain.Commands.Clinic;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Clinic
{
    public sealed record UpdateClinicCommandHandler : ICommandHandler<UpdateClinicCommand, Guid>
    {
        private readonly IDbContext _context;

        public UpdateClinicCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(UpdateClinicCommand request, CancellationToken cancellationToken)
        {
            var clinic = await _context.Clinics
                .FirstOrDefaultAsync(x => x.INN == request.INN 
                && x.MFI == request.MFI 
                && x.Name == request.Name, cancellationToken);

            if (clinic != null)
            {
                throw new DublicationException();
            }

            clinic.MFI = request.MFI;
            clinic.ParentId = request.ParentId;
            clinic.OKED = request.OKED;
            clinic.INN = request.INN;
            clinic.Name = request.Name;
            clinic.LogoUrl = request.LogoUrl;
            clinic.OKONX = request.OKONX;

            _context.Clinics.Update(clinic);
            await _context.SaveChangesAsync(cancellationToken);

            return clinic.Id;
        }
    }
}
