using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.Profession
{
    public sealed record UpdateProfessionCommand(Guid Id) : ICommand<Guid>
    {
        [Required]
        public string Name { get; init; }
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
        [Required]
        public string Code { get; init; }
    }
}
