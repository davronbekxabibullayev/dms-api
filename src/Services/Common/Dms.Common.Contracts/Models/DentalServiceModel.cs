using Dms.Common.Enums;

namespace Dms.Common.Contracts.Models
{
    public record DentalServiceModel : Localizable
    {
        public Guid Id { get; init; }
        public string Code { get; init; }
        public string Description { get; init; }
        public Guid ServiceCategoryId { get; init; }
        public double CurrentPrice { get; init; }
        public ServiceCategoryModel ServiceCategoryModel { get; init; }
        public DentalServiceType DentalServiceType { get; init; }

    }
}
