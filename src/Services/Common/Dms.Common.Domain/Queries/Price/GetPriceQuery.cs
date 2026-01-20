using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Price
{
    public sealed record GetPriceQuery(Guid Id) : IQuery<PriceModel>
    {
    }
}
