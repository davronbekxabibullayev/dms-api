using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.ServiceCategory
{
    public sealed record UpdateServiceCategoryCommand(Guid Id, string Code) : ICommand<Guid>
    {
        [Required]
        public string Name { get; init; }
        [Required]
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
    }
}
