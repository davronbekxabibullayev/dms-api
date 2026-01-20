using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.Specialization
{
    public sealed record CreateSpecializationCommand : ICommand<Guid>
    {
        [Required]
        public string Name { get; init; }
        [Required]
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
        [Required]
        public string Code { get; set; }
        [Required]
        public Guid ProfessionId { get; set; }
    }
}
