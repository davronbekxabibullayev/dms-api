using Dms.Clinic.Domain.Commands.Partner;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Partner
{
    public sealed record UpdatePartnerCommandHandler : ICommandHandler<UpdatePartnerCommand, Guid>
    {
        private readonly IDbContext _clinicalDbContext;

        public UpdatePartnerCommandHandler(IDbContext clinicDbContext)
        {
            _clinicalDbContext = clinicDbContext;
        }

        public async Task<Guid> Handle(UpdatePartnerCommand request, CancellationToken cancellationToken)
        {
            var partner = await _clinicalDbContext.Partners
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (partner == null)
            {
                throw new NotFoundException(request.FullName);
            }

            partner.ShortName = request.ShortName;
            partner.FullName = request.FullName;
            partner.TermValue = request.TermValue;
            partner.TermType = request.TermType;


            _clinicalDbContext.Partners.Update(partner);
            await _clinicalDbContext.SaveChangesAsync(cancellationToken);

            return partner.Id;
        }
    }
}