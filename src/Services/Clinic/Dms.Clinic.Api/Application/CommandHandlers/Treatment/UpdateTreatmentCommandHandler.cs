using Dms.Clinic.Domain.Commands.Treatment;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Treatment
{
    public sealed record UpdateTreatmentCommandHandler : ICommandHandler<UpdateTreatmentCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;

        public UpdateTreatmentCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<Guid> Handle(UpdateTreatmentCommand request, CancellationToken cancellationToken)
        {
            var treatment = await _clinicDbContext.Treatments.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (treatment == null)
            {
                throw new NotFoundException();
            }

            treatment.Status = request.Status;
            treatment.PatientId = request.PatientId;
            treatment.From = request.From;
            treatment.To = request.To;
            treatment.EmployeeId = request.EmployeeId;

            _clinicDbContext.Treatments.Update(treatment);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return treatment.Id;
        }
    }
}
