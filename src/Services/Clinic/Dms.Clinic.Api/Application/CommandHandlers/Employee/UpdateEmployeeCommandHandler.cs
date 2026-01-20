using Dms.Clinic.Domain.Commands.Employee;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.EmployeeAddress
{
    public sealed class UpdateEmployeeCommandHandler : ICommandHandler<UpdateEmployeeCommand, Guid>
    {
        private readonly IDbContext _context;
        public UpdateEmployeeCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException();
            }

            employee.FirstName = request.FirstName;
            employee.LastName = request.LastName;
            employee.MiddleName = request.MiddleName;
            employee.Gender = request.Gender;
            employee.BirthDate = request.BirthDate;
            employee.ProfessionId = request.ProfessionId;

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync(cancellationToken);

            return employee.Id;
        }
    }
}
