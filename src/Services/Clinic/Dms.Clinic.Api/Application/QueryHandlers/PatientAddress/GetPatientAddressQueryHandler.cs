using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.PatientAddress;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.PatientAddress
{
    public sealed record GetPatientAddressQueryHandler : IQueryHandler<GetPatientAddressQuery, PatientAddressModel>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetPatientAddressQueryHandler(IDbContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<PatientAddressModel> Handle(GetPatientAddressQuery request, CancellationToken cancellationToken)
        {
            var patientAddress = await _context.PatientAddresses
                                               .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (patientAddress == null)
            {
                throw new NotFoundException("Patient's address is not found!");
            }

            var patientAddressModel = new PatientAddressModel(patientAddress.Id,
                                                              patientAddress.PatientId,
                                                              patientAddress.CityId,
                                                              patientAddress.AddressLine1,
                                                              patientAddress.AddressLine2,
                                                              patientAddress.IsActive,
                                                              patientAddress.AddressType);

            return patientAddressModel;
        }
    }
}
