using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Diagnose;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class DiagnoseProfile : Profile
    {
        public DiagnoseProfile()
        {
            CreateMap<Diagnose, DiagnoseModel>();
            CreateMap<DiagnoseModel, Diagnose>();
            CreateMap<CreateDiagnoseCommand, Diagnose>();
            CreateMap<UpdateDiagnoseCommand, Diagnose>();
        }
    }
}
