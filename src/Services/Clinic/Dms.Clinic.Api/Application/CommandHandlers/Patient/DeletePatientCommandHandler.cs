using Dms.Clinic.Domain.Commands.Patient;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Patient
{
    public sealed record DeletePatientCommandHandler : ICommandHandler<DeletePatientCommand, bool>
    {
        private readonly IDbContext _context;

        public DeletePatientCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeletePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (patient == null)
            {
                throw new NotFoundException();
            }

            patient.IsDeleted = true;

            _context.Patients.Update(patient);
            var check = await _context.SaveChangesAsync(cancellationToken);

            return check > 0;
        }
    }
}
