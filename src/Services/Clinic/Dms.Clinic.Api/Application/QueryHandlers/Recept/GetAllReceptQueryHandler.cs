using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Recept;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Recept
{
    public sealed record GetAllReceptQueryHandler : IQueryHandler<GetAllReceptQuery, IEnumerable<ReceptModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;
        public GetAllReceptQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;

        }
        public async Task<IEnumerable<ReceptModel>> Handle(GetAllReceptQuery request, CancellationToken cancellationToken)
        {
            var recepts = await _clinicDbContext.Recepts.ProjectTo<ReceptModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (recepts.Count == 0)
            {
                throw new NotFoundException();
            }

            return recepts;
        }
    }
}
