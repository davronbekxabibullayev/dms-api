using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Partner;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class PartnerProfile : Profile
    {
        public PartnerProfile()
        {
            CreateMap<CreatePartnerCommand, Partner>();
            CreateMap<UpdatePartnerCommand, Partner>();
            CreateMap<Partner, PartnerModel>();
        }
    }
}
