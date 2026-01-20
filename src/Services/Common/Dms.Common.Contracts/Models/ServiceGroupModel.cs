namespace Dms.Common.Contracts.Models
{
    public record ServiceGroupModel(Guid Id, string Code) : Localizable
    {
        public ICollection<DentalServiceModel> DentalServices { get; set; }
    }
}
