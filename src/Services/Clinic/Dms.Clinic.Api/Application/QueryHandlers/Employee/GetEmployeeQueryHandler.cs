using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Employee;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Employee
{
    public record GetEmployeeQueryHandler : IQueryHandler<GetEmployeeQuery, EmployeeModel>
    {
        private readonly IDbContext _dbContext;
        public GetEmployeeQueryHandler(IDbContext context)
        {
            _dbContext = context;
        }
        public async Task<EmployeeModel> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
        {
            var employee = await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)
                            ?? throw new NotFoundException("\"The employee that you are searching\"'s");

            return new EmployeeModel(employee.Id, employee.FirstName,
                                     employee.MiddleName,
                                     employee.LastName,
                                     employee.BirthDate,
                                     employee.Gender,
                                     employee.ProfessionId);
        }
    }
}
