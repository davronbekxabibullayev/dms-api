using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.ServiceGroup
{
    public sealed record SearchServiceGroupsQuery(string Name) : IQuery<IEnumerable<ServiceGroupModel>>
    {
    }
}
