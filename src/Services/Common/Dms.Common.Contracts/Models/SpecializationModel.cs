namespace Dms.Common.Contracts.Models
{
    public record SpecializationModel(Guid Id, string Code, Guid ProfessionId) : Localizable
    {
        public ProfessionModel Profession { get; init; }
    }
}
