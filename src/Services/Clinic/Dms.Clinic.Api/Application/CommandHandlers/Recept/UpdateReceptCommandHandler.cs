using Dms.Clinic.Domain.Commands.Recept;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Recept
{
    public sealed record UpdateReceptCommandHandler : ICommandHandler<UpdateReceptCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public UpdateReceptCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<Guid> Handle(UpdateReceptCommand request, CancellationToken cancellationToken)
        {
            var recept = await _clinicDbContext.Recepts.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (recept == null)
            {
                throw new NotFoundException();
            }

            recept.PartnerId = request.PartnerId;
            recept.Status = request.Status;
            recept.MomentPrice = request.MomentPrice;
            recept.ClinicId = request.ClinicId;
            recept.EmployeeId = request.EmployeeId;
            recept.TreatmentId = request.TreatmentId;
            recept.AppointmentId = request.AppointmentId;
            recept.Description = request.Description;
            recept.Status = request.Status;
            recept.Date = request.Date;
            recept.IsDeleted = false;
            recept.PartnerId = request.PartnerId;

            _clinicDbContext.Recepts.Update(recept);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);
            return recept.Id;
        }
    }
}
