using Dms.Clinic.Domain.Commands.Treatment;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Treatment
{
    public sealed record CreateTreatmentCommandHandler : ICommandHandler<CreateTreatmentCommand, Guid>
    {
        private readonly IDbContext _context;
        public CreateTreatmentCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateTreatmentCommand request, CancellationToken cancellationToken)
        {

            var treatment = await _context.Treatments.FirstOrDefaultAsync(a => a.PatientId == request.PatientId
                                    && a.EmployeeId == request.EmployeeId
                                    && a.From == request.From
                                    && a.To == request.To
                                    && a.Status == request.Status
                                    && a.IsDeleted == false, cancellationToken);

            if (treatment != null)
            {
                throw new AlreadyExistException();
            }

            var _treatment = new Domain.Entities.Treatment()
            {
                PatientId = request.PatientId,
                EmployeeId = request.EmployeeId,
                From = request.From,
                To = request.To,
                Status = request.Status,
                IsDeleted = false,
            };

            await _context.Treatments.AddAsync(_treatment, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return treatment.Id;
        }
    }
}
