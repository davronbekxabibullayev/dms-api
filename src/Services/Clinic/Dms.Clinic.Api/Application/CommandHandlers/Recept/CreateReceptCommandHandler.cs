using Dms.Clinic.Domain.Commands.Recept;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Recept
{
    public sealed record CreateReceptCommandHandler : ICommandHandler<CreateReceptCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;

        public CreateReceptCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<Guid> Handle(CreateReceptCommand request, CancellationToken cancellationToken)
        {
            var recept = await _clinicDbContext.Recepts.FirstOrDefaultAsync(a => a.PatientId ==
                        request.PatientId
                        && a.AppointmentId == request.AppointmentId
                        && a.Date == request.Date, cancellationToken);

            if (recept != null)
            {
                throw new AlreadyExistException();
            }

            recept.PatientId = request.PatientId;
            recept.EmployeeId = request.EmployeeId;
            recept.ClinicId = request.ClinicId;
            recept.TreatmentId = request.TreatmentId;
            recept.AppointmentId = request.AppointmentId;
            recept.Description = request.Description;
            recept.MomentPrice = request.MomentPrice;
            recept.Status = request.Status;
            recept.Date = request.Date;
            recept.IsDeleted = false;
            recept.PartnerId = request.PartnerId;

            await _clinicDbContext.Recepts.AddAsync(recept, cancellationToken);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return recept.Id;
        }
    }
}
