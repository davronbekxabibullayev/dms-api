using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Contracts.Requests.Patient;
using Dms.Clinic.Contracts.Requests.PatientAddress;

namespace Dms.Clinic.Client
{
    public interface IClinicClient
    {
        Task<PatientModel> GetPatientAsync(Guid id);
        Task<PatientAddressModel> CreatePatientAddressAsync(CreatePatientAddressRequest adress);
        Task<PatientModel> CreatePatientAsync(CreatePatientRequest patient);
    }
}
