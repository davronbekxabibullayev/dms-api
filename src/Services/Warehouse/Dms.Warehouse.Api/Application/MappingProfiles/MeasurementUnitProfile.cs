using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.MeasurementUnit;
using Dms.Warehouse.Domain.Entities;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class MeasurementUnitProfile : Profile
    {
        public MeasurementUnitProfile()
        {
            CreateMap<CreateMeasurementUnitCommand, MeasurementUnit>();
            CreateMap<UpdateMeasurementUnitCommand, MeasurementUnit>();
            CreateMap<MeasurementUnit, MeasurementUnitModel>();
        }
    }
}
