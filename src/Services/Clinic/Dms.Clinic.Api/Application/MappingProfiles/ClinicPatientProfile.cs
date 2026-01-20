using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicPatient;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ClinicPatientProfile : Profile
    {
        public ClinicPatientProfile()
        {
            CreateMap<CreateClinicPatientCommand, ClinicPatient>();
            CreateMap<UpdateClinicPatientCommand, ClinicPatient>();
            CreateMap<ClinicPatient, ClinicPatientModel>();
        }
    }
}
