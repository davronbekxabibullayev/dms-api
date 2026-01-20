using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Patient;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Patient
{
    public sealed record GetAllpatientsQueryHandler : IQueryHandler<GetAllPatientQuery, IEnumerable<PatientModel>>
    {
        private readonly IDbContext _context;

        public GetAllpatientsQueryHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<PatientModel>> Handle(GetAllPatientQuery request, CancellationToken cancellationToken)
        {
            var patients = await _context.Patients.ToListAsync(cancellationToken)
                ?? throw new NotFoundException();

            var result = patients.Select(x => new PatientModel(x.Id, x.FirstName, x.LastName, x.MiddleName, x.BirthDate, x.Gender, x.Email, x.PhoneNumber));

            return result;
        }
    }
}
