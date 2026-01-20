using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.DentalServiceGroup
{
    public sealed record GetDentalServiceGroupsQuery : IQuery<IEnumerable<DentalServiceGroupModel>>
    {
    }
}
