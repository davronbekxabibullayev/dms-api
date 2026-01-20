using Dms.Clinic.Domain.Commands.Recept;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Recept
{
    public sealed record DeleteReceptCommandHandler : ICommandHandler<DeleteReceptCommand, bool>
    {
        private readonly IDbContext _clinicDbContext;

        public DeleteReceptCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<bool> Handle(DeleteReceptCommand request, CancellationToken cancellationToken)
        {
            var recept = await _clinicDbContext.Recepts.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (recept == null)
            {
                throw new NotFoundException();
            }

            recept.IsDeleted = true;

            _clinicDbContext.Recepts.Update(recept);
            var check = await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return check > 0;
        }
    }
}
