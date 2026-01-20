using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.Tooth
{
    public sealed record CreateToothCommand : ICommand<Guid>
    {
        public string Name { get; init; }
        [Required]
        public string Code { get; init; }
        public ToothType Type { get; init; }
        public ToothLocation Location { get; init; }
        public string DefaultImageUrl { get; init; }
    }
}
