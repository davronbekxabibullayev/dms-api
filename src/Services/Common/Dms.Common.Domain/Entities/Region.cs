using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class Region : LocalizableEntity, IDeletable
    {
        public Region()
        {
            Cities = new HashSet<City>();
        }

        public Guid CountryId { get; set; }
        public string Code { get; set; }
        public string DigitCode { get; set; }
        public bool IsDeleted { get; set; }
        public virtual Country Country { get; set; }
        public virtual ICollection<City> Cities { get; set; }
    }
}
