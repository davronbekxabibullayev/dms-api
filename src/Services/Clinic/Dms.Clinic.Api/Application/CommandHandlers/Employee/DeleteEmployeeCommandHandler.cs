using Dms.Clinic.Domain.Commands.Employee;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.EmployeeAddress
{
    public sealed record DeleteEmployeeCommandHandler : ICommandHandler<DeleteEmployeeCommand, bool>
    {
        private readonly IDbContext _context;
        public DeleteEmployeeCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException();
            }

            employee.IsDeleted = true;
            _context.Employees.Update(employee);
            var check = await _context.SaveChangesAsync(cancellationToken);

            return check > 0;
        }
    }
}
