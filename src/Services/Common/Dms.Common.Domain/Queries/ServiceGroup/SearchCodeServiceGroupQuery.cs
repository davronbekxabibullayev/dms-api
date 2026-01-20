using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.ServiceGroup
{
    public sealed record SearchCodeServiceGroupQuery(string Code) : IQuery<ServiceGroupModel>
    {
    }
}
