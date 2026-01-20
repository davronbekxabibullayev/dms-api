using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Recept;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Recept
{
    public sealed record GetReceptQueryHandler : IQueryHandler<GetReceptQuery, ReceptModel>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetReceptQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<ReceptModel> Handle(GetReceptQuery request, CancellationToken cancellationToken)
        {
            var recept = await _clinicDbContext.Recepts.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (recept == null)
            {
                throw new NotFoundException();
            }

            var recept1 = _mapper.Map<ReceptModel>(recept);

            return recept1;
        }
    }
}
