using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Diagnose;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Diagnose
{
    public sealed record GetDiagnoseQueryHandler : IQueryHandler<GetDiagnoseQuery, DiagnoseModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetDiagnoseQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<DiagnoseModel> Handle(GetDiagnoseQuery request, CancellationToken cancellationToken)
        {
            var diagnose = await _dbContext.Diagnoses.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<DiagnoseModel>(diagnose);
        }
    }
}
