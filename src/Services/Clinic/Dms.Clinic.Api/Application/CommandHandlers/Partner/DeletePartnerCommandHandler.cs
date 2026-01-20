using Dms.Clinic.Domain.Commands.Partner;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Partner
{
    public sealed record DeletePartnerCommandHandler : ICommandHandler<DeletePartnerCommand, bool>
    {
        private readonly IDbContext _clinicDbContext;

        public DeletePartnerCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<bool> Handle(DeletePartnerCommand request, CancellationToken cancellationToken)
        {
            var partner = await _clinicDbContext.Partners
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (partner == null)
            {
                throw new NotFoundException();
            }

            partner.IsDeleted = true;

            _clinicDbContext.Partners.Update(partner);
            var result = await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
