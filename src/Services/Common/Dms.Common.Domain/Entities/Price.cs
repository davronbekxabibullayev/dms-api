using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class Price : Entity
    {
        public DateTimeOffset FromDate { get; set; }
        public double Amount { get; set; }
        public Guid DentalServiceId { get; set; }
        public virtual DentalService DentalService { get; set; }
    }
}
