using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Partner
{
    public sealed record GetPartnerByIdQuery(Guid Id) : IQuery<PartnerModel>;
}
