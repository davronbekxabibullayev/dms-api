using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class Country : LocalizableEntity, IDeletable
    {
        public Country()
        {
            Regions = new HashSet<Region>();
        }
        public string Code { get; set; }
        public bool IsDeleted { get; set; }
        public string DigitCode { get; set; }
        public virtual ICollection<Region> Regions { get; set; }
    }
}
