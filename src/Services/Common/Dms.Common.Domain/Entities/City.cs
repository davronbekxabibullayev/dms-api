using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class City : LocalizableEntity, IDeletable
    {
        public Guid RegionId { get; set; }
        public string Code { get; set; }
        public string DigitCode { get; set; }
        public bool IsDeleted { get; set; }

        public virtual Region Region { get; set; }
    }
}
