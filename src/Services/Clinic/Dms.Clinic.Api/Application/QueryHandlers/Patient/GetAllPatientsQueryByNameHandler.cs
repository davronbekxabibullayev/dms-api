using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Patient;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Patient
{
    public sealed record GetAllPatientsQueryByNameHandler : IQueryHandler<GetAllPatientByNameQuery, IEnumerable<FullEmployeeModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetAllPatientsQueryByNameHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<FullEmployeeModel>> Handle(GetAllPatientByNameQuery request, CancellationToken cancellationToken)
        {
            var fullEmployeeModels = new List<FullEmployeeModel>();
            var patients = await _clinicDbContext.Patients.Include(x=>x.PatientAddresses).Where(a => a.FirstName.ToLower().Contains(request.Name.ToLower())
                                                            || a.LastName.ToLower().Contains(request.Name.ToLower())
                                                            || a.MiddleName.ToLower().Contains(request.Name.ToLower()))
                                                            .ToListAsync(cancellationToken);
            foreach (var patient in patients)
            {
                var patientAdress = patient.PatientAddresses.FirstOrDefault(x => x.IsActive == true);
                fullEmployeeModels.Add(new FullEmployeeModel(patient.Id,
                                                            patient.FirstName,
                                                            patient.LastName,
                                                            patient.MiddleName,
                                                            patient.BirthDate,
                                                            patient.Gender,
                                                            patient.Email,
                                                            patient.PhoneNumber,
                                                            patientAdress.CityId,
                                                            patientAdress.AddressLine1,
                                                            patientAdress.AddressLine2));    
            }


            

            return fullEmployeeModels;
        }
    }
}
