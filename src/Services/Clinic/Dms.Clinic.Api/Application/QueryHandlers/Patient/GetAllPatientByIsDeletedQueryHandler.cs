using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Patient;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Patient
{
    /*public sealed record GetAllPatientByIsDeletedQueryHandler : IQueryHandler<GetAllPatientByIsDeletedQuery, IEnumerable<FullEmployeeModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetAllPatientByIsDeletedQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
       
    }*/
}
