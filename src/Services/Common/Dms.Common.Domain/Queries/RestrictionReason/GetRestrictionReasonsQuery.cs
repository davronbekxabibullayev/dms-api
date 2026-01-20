using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.RestrictionReason
{
    public sealed record GetRestrictionReasonsQuery : IQuery<IEnumerable<RestrictionReasonModel>>;
    
}
