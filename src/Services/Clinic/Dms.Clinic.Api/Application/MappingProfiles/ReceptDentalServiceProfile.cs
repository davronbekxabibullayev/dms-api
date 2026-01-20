using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ReceptDentalService;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ReceptDentalServiceProfile : Profile
    {
        public ReceptDentalServiceProfile()
        {
            CreateMap<CreateReceptDentalServiceCommand, ReceptDentalService>();
            CreateMap<UpdateReceptDentalServiceCommand, ReceptDentalService>();
            CreateMap<ReceptDentalService, ReceptDentalServiceModel>();
        }
    }
}
