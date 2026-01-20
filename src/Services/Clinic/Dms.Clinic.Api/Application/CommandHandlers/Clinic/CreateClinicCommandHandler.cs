using Dms.Clinic.Domain.Commands.Clinic;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Clinic
{

    public sealed record CreateClinicCommandHandler : ICommandHandler<CreateClinicCommand, Guid>
    {
        private readonly IDbContext _context;

        public CreateClinicCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateClinicCommand request, CancellationToken cancellationToken)
        {
            var clinic = await _context.Clinics.FirstOrDefaultAsync(x => x.INN == request.INN
                                                && x.MFI == request.MFI
                                                && x.Name == request.Name, cancellationToken);

            if (clinic != null)
            {
                throw new DublicationException();
            }
            var _clinic = new Domain.Entities.Clinic
            {
                MFI = request.MFI,
                Name = request.Name,
                OKED = request.OKED,
                INN = request.INN,
                ParentId = request.ParentId,
                OKONX = request.OKONX,
                LogoUrl = "ssomfs"
            };

            await _context.Clinics.AddAsync(_clinic, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return _clinic.Id;
        }
    }
}
