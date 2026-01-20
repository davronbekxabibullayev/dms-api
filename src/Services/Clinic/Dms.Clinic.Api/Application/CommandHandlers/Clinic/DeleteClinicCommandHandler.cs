using Dms.Clinic.Domain.Commands.Clinic;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Clinic
{
    public sealed record DeleteClinicCommandHandler : ICommandHandler<DeleteClinicCommand, bool>
    {
        private readonly IDbContext _context;
        public DeleteClinicCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteClinicCommand request, CancellationToken cancellationToken)
        {
            var clinic = await _context.Clinics
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            
            if (clinic is null) 
            {
                throw new NotFoundException(); 
            }

            _context.Clinics.Remove(clinic);
            var check = await _context.SaveChangesAsync(cancellationToken);

            return check > 0;
        }
    }
}
