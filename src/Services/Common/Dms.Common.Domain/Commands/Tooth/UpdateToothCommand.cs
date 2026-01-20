using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Common.Domain.Commands.Tooth
{
    public sealed record UpdateToothCommand : ICommand<Guid>
    {
        public string Name { get; init; }
        public string Code { get; init; }
        public ToothType Type { get; init; }
        public ToothLocation Location { get; init; }
        public string DefaultImageUrl { get; init; }
    }
}
