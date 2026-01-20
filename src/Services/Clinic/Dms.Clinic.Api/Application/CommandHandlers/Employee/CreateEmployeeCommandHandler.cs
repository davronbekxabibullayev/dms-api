using Dms.Clinic.Domain.Commands.Employee;
using Dms.Clinic.Domain.Entities;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.EmployeeAddress
{
    public sealed record CreateEmployeeCommandHandler : ICommandHandler<CreateEmployeeCommand, Guid>
    {
        private readonly IDbContext _context;

        public CreateEmployeeCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(x => x.FirstName == request.FirstName &&
                x.BirthDate == request.BirthDate &&
                x.ProfessionId == request.ProfessionId, cancellationToken);

            if (employee != null)
            {
                throw new AlreadyExistException("Epmloyee");
            }

            var _employee = new Employee()
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                MiddleName = request.MiddleName,
                Gender = request.Gender,
                ProfessionId = request.ProfessionId,
                BirthDate = request.BirthDate
            };

            await _context.Employees.AddAsync(_employee, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return _employee.Id;
        }
    }
}
