using Dms.Clinic.Domain.Commands.Treatment;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Treatment
{
    public sealed record DeleteTreatmentCommandHandler : ICommandHandler<DeleteTreatmentCommand, bool>
    {
        private readonly IDbContext _clinicDbContext;
        public DeleteTreatmentCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<bool> Handle(DeleteTreatmentCommand request, CancellationToken cancellationToken)
        {
            var treatment = await _clinicDbContext.Treatments.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (treatment == null)
            {
                throw new NotFoundException();
            }

            treatment.IsDeleted = true;

            _clinicDbContext.Treatments.Update(treatment);
            var check = await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return check > 0;
        }
    }
}
