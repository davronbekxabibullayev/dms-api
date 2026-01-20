using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Tooth
{
    public sealed record SearchCodeTeethQuery(string Code) : IQuery<ToothModel>
    {
    }
}
