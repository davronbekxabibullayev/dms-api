using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Warehouse.Domain.Entities
{
    public class MeasurementUnit : LocalizableEntity
    {
        public string ShortName { get; set; }
        public MeasurementType Type { get; set; }
        public double Multiplier { get; set; }
    }
}
