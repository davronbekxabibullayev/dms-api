using Dms.Common.Entities;

namespace Dms.Warehouse.Domain.Entities
{
    public class ProductProvider : Entity, IDeletable
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Details { get; set; }
        public bool IsDeleted { get; set; }
    }
}
