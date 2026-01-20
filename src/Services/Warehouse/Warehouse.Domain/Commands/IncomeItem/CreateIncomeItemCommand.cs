using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.IncomeItem
{
    public sealed record CreateIncomeItemCommand(Guid SkuId,
        double Markup,
        Guid ProductId,
        Guid ProductIncomeId,
        Guid ProductProviderId) : ICommand<Guid>;
}
