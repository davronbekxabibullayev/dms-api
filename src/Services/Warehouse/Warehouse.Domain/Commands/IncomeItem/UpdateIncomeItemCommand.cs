using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.IncomeItem
{
    public sealed record UpdateIncomeItemCommand(Guid Id,
        Guid SkuId,
        double Markup,
        Guid ProductId,
        Guid ProductIncomeId,
        Guid ProductProviderId) : ICommand<Guid>;
}
