using Dms.Clinic.Domain.Commands.Patient;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Patient
{
    public sealed record UpdatePatientCommandHandler : ICommandHandler<UpdatePatientCommand, Guid>
    {
        private readonly IDbContext _context;
        public UpdatePatientCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (patient is null)
            {
                throw new NotFoundException();
            }

            patient.BirthDate = request.BirthDate;
            patient.FirstName = request.FirstName;
            patient.LastName = request.LastName;
            patient.MiddleName = request.MiddleName;
            patient.Gender = request.Gender;

            _context.Patients.Update(patient);
            await _context.SaveChangesAsync(cancellationToken);

            return patient.Id;
        }
    }
}
