using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public  class RestrictionReason : LocalizableEntity, IDeletable
    {
        public string Code { get; set; }
        public bool IsDeleted { get; set; }
    }
}
