using Dms.Common.Enums;

namespace Dms.Common.Contracts.Models
{
    public record ToothModel
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string Code { get; init; }
        public ToothType Type { get; init; }
        public ToothLocation Location { get; init; }
        public string DefaultImageUrl { get; init; }
    }
}
