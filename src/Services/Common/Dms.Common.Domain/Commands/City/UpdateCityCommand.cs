using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.City
{
    public sealed record UpdateCityCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        [Required]
        public string Name { get; init; }
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
        [Required]
        public Guid RegionId { get; init; }
        [Required]
        public string Code { get; init; }
        [Required]
        public string DigitCode { get; init; }
    }
}
