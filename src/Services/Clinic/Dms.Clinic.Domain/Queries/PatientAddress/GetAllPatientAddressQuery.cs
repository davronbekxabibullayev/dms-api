using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.PatientAddress
{
    public sealed record GetAllPatientAddressQuery : IQuery<IEnumerable<PatientAddressModel>>;
}
