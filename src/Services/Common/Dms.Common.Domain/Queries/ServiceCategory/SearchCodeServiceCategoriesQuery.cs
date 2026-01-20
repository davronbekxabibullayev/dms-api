using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.ServiceCategory
{
    public sealed record SearchCodeServiceCategoriesQuery(string[] Codes) : IQuery<IEnumerable<ServiceCategoryModel>>
    {
    }
}
