using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.ClinicPatient
{
    public sealed record GetAllClinicPatient : IQuery<IEnumerable<ClinicPatientModel>>;
}
