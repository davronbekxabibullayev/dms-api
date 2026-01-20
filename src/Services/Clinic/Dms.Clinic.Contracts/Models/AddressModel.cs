using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public  record AddressModel(string AddressLine1,string AddressLine2,AddressType AddressType,Guid CityId);
}
