using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.ServiceCategory
{
    public sealed record SearchCodeServiceCategoryQuery(string Code) : IQuery<ServiceCategoryModel>
    {
    }
}
