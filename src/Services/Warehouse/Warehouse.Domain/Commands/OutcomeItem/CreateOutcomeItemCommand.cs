using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.OutcomeItem
{
    public sealed record CreateOutcomeItemCommand(Guid SkuId,
        double Markup,
        Guid ProductId,
        Guid ProductOutcomeId,
        Guid ProductProviderId) : ICommand<Guid>;
}
