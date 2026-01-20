using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Patient;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Patient
{
    public sealed record GetPatientQueryHandler : IQueryHandler<GetPatientQuery, PatientModel>
    {
        private readonly IDbContext _context;
        public GetPatientQueryHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<PatientModel> Handle(GetPatientQuery request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException();

            return new PatientModel(patient.Id, patient.FirstName,
                                    patient.MiddleName,
                                    patient.LastName,
                                    patient.BirthDate,
                                    patient.Gender,
                                    patient.Email,
                                    patient.PhoneNumber);
        }
    }
}
