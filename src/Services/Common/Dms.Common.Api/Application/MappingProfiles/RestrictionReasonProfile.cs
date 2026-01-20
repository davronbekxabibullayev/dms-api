using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.RestrictionReason;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class RestrictionReasonProfile : Profile
    {
        public RestrictionReasonProfile()
        {
            CreateMap<RestrictionReason, CreateRestrictionReasonCommand>();
            CreateMap<CreateRestrictionReasonCommand, RestrictionReason>();
            CreateMap<UpdateRestrictionReasonCommand, RestrictionReason>();
            CreateMap<RestrictionReasonModel, RestrictionReason>();
            CreateMap<RestrictionReason, RestrictionReasonModel>();
        }
    }
}

