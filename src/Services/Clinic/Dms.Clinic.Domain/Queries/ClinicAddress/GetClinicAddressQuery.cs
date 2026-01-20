using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.ClinicAddress
{
    public sealed record ClinicAddressQuery(Guid Id) : IQuery<ClinicWithAddressRequest>;
}
