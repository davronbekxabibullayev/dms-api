using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.City
{
    public sealed record CreateCityCommand : ICommand<Guid>
    {
        [Required]
        public string Name { get; init; }
        [Required]
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
        [Required]
        public Guid RegionId { get; init; }
        [Required]
        public string Code { get; init; }
        public string DigitCode { get; init; }
    }
}
