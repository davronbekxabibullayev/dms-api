using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicRoom;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ClinicRoomProfile:Profile
    {
        public ClinicRoomProfile()
        {
            CreateMap<CreateClinicRoomCommand, ClinicRoom>();
            CreateMap<UpdateClinicRoomCommand, ClinicRoom>();
            CreateMap<ClinicRoom, ClinicRoomModel>();
        }
    }
}
