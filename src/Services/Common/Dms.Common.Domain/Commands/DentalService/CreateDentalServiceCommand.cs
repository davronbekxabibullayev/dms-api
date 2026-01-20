using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.DentalService
{
    public sealed record CreateDentalServiceCommand : ICommand<Guid>
    {
        [Required]
        public string Name { get; init; }
        [Required]
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
        [Required]
        public string Code { get; set; }
        public string Description { get; set; }
        [Required]
        public Guid ServiceCategoryId { get; set; }
        public DentalServiceType DentalServiceType { get; set; }

    }
}
