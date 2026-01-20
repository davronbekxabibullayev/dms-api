using Dms.Clinic.Domain.Commands.Patient;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Patient
{
    public sealed record CreatePatientCommandHandler : ICommandHandler<CreatePatientCommand, Guid>
    {
        private readonly IDbContext _context;

        public CreatePatientCommandHandler(IDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(x => x.FirstName == request.FirstName &&
                                    x.BirthDate == request.BirthDate &&
                                    x.LastName == request.LastName, cancellationToken);
            if (patient != null)
            {
                throw new DublicationException($"{patient.FirstName}");
            }

            patient = new Domain.Entities.Patient
            {
                BirthDate = request.BirthDate,
                FirstName = request.FirstName,
                Email = request.Email,
                Gender = request.Gender,
                LastName = request.LastName,
                MiddleName = request.MiddleName,
                PhoneNumber = request.PhoneNumber
            };

            await _context.Patients.AddAsync(patient, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return patient.Id;
        }
    }
}
