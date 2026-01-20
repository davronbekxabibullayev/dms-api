using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Api.Application.QueryHandlers.Specialization
{
    public sealed record SearchSpecializationQuery(string Name) : IQuery<IEnumerable<SpecializationModel>>
    {
    }
}
