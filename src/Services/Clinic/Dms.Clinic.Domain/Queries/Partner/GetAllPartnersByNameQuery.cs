using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Partner
{
    public sealed record GetAllPartnersByNameQuery(string Name) : IQuery<IEnumerable<PartnerModel>>;
}
