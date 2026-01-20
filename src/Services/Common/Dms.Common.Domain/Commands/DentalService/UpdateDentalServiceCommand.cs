using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.DentalService
{
    public sealed record UpdateDentalServiceCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        [Required]
        public string Name { get; init; }
        [Required]
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
        [Required]
        public string Code { get; init; }
        public string Description { get; init; }
        [Required]
        public Guid ServiceCategoryId { get; init; }
        public DentalServiceType DentalServiceType { get; set; }

    }
}
