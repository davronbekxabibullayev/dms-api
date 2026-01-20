using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Employee;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Employee
{
    public sealed record GetAllEmployeeByNameQueryHandler : IQueryHandler<GetAllEmployeeByNameQuery, IEnumerable<EmployeeModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetAllEmployeeByNameQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<EmployeeModel>> Handle(GetAllEmployeeByNameQuery request, CancellationToken cancellationToken)
        {
            var employees = await _clinicDbContext.Employees.Where(a => a.FirstName.ToLower().Contains(request.Name.ToLower())
                                                                || a.LastName.ToLower().Contains(request.Name.ToLower())
                                                                || a.MiddleName.ToLower().Contains(request.Name.ToLower())
                                                                ).ProjectTo<EmployeeModel>(_mapper.ConfigurationProvider)
                                                                .ToListAsync(cancellationToken);

            if (employees.Count == 0)
            {
                throw new NotFoundException();
            }

            return employees;
        }
    }
}
