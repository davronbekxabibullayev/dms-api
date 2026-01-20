using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.DentalServiceGroup
{
    public sealed record UpdateDentalServiceGroupCommand : ICommand<Guid>
    {
        public Guid Id { get; set; }
        [Required]
        public Guid DentalServiceId { get; init; }
        [Required]
        public Guid ServiceGroupId { get; init; }
    }
}
