using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.DentalServiceGroup
{
    public sealed record CreateDentalServiceGroupCommand : ICommand<Guid>
    {
        [Required]
        public Guid DentalServiceId { get; init; }
        [Required]
        public Guid ServiceGroupId { get; init; }
    }
}
