using Dms.Clinic.Domain.Commands.Partner;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Partner
{
    public sealed record CreatePartnreCommandHandler : ICommandHandler<CreatePartnerCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public CreatePartnreCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<Guid> Handle(CreatePartnerCommand request, CancellationToken cancellationToken)
        {
            var partner = await _clinicDbContext.Partners
                .FirstOrDefaultAsync(a => a.FullName == request.FullName &&
                    a.ShortName == request.ShortName, cancellationToken);

            if (partner != null)
            {
                throw new DublicationException($"{request.FullName}");
            }

            var _partner = new Domain.Entities.Partner()
            {
                FullName = request.FullName,
                TermType = request.TermType,
                ShortName = request.ShortName,
                TermValue = request.TermValue,
                IsDeleted = false
            };

            await _clinicDbContext.Partners.AddAsync(_partner, cancellationToken);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return _partner.Id;
        }
    }
}
