using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.PatientThooth;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class PatientToothProfile : Profile
    {
        public PatientToothProfile()
        {
            CreateMap<CreatePatientToothCommand, PatientTooth>();
            CreateMap<UpdatePatientToothCommand, PatientTooth>();
            CreateMap<PatientTooth, PatientToothModel>();
        }
    }
}
