using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Employee;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Employee
{
    public sealed record GetAllEmployeeQueryHandler : IQueryHandler<GetAllEmployeeQuery, IEnumerable<EmployeeModel>>
    {
        private readonly IDbContext _context;
        public GetAllEmployeeQueryHandler(IDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeModel>> Handle(GetAllEmployeeQuery request, CancellationToken cancellationToken)
        {
            var employees = await _context.Employees.ToListAsync(cancellationToken)
                ?? throw new NotFoundException("\"The employee that you are searching\"'s");

            return employees.Select(x => new EmployeeModel(x.Id,
                                                           x.FirstName,
                                                           x.MiddleName,
                                                           x.LastName,
                                                           x.BirthDate,
                                                           x.Gender,
                                                           x.ProfessionId)).ToList();
        }
    }
}
