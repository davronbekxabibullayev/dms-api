using Dms.Clinic.Contracts.Requests.Patient;
using Dms.Clinic.Contracts.Requests.PatientAddress;

namespace Dms.Appointment.Contracts.Requests.Appoitment
{
    public sealed record CreateAnonymAppointmentRequest(DateTimeOffset Date,
        Guid AttandanceId,
        CreatePatientRequest CreatePatient,
        CreatePatientAddressRequest CreatePatientAddress);
}
