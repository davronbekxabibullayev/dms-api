using Dms.Clinic.Contracts.Requests.Patient;
using Dms.Clinic.Contracts.Requests.PatientAddress;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Utils;
using System.Text.Json.Serialization;

namespace Dms.Appointment.Domain.Commands.Appointment
{
    public class CreateAnonymAppointmentRequestCommand:ICommand<Guid>
    {
        [JsonConverter(typeof(DateTimeOffsetConverter))]
        public DateTimeOffset appointDate { get; set; }
        public Guid AttendanceId { get; set; }
        public CreatePatientRequest Patient { get; set; }
        public CreatePatientAddressRequest PatientAddress { get; set; }
        
    };
}
