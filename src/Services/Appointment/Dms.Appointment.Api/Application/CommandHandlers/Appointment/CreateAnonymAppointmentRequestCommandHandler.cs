using Dms.Appointment.Domain.Commands.Appointment;
using Dms.Clinic.Client;
using Dms.Common.Abstractions.Mediator;
using MediatR;

namespace Dms.Appointment.Api.Application.CommandHandlers.Appointment
{
    public sealed record CreateAnonymAppointmentRequestCommandHandler : ICommandHandler<CreateAnonymAppointmentRequestCommand, Guid>
    {
        private readonly IClinicClient _clinicClient;
        private readonly IMediator _mediator;

        public CreateAnonymAppointmentRequestCommandHandler(IClinicClient clinicClient, IMediator mediator)
        {
            _clinicClient = clinicClient;
            _mediator = mediator;
        }
        public async Task<Guid> Handle(CreateAnonymAppointmentRequestCommand request, CancellationToken cancellationToken)
        {
            var result = Guid.Empty;

            if (request.PatientAddress.PatientId is not null)
            {
                result = await _mediator.Send(new CreateAnonymAppointmentCommand(
                                                                                  request.appointDate,
                                                                                  request.AttendanceId,
                                                                                  request.Patient.FirstName,
                                                                                  request.Patient.LastName,
                                                                                  request.Patient.MiddleName,
                                                                                  request.Patient.BirthDate,
                                                                                  request.Patient.Gender,
                                                                                  request.Patient.Details,
                                                                                  request.Patient.PhoneNumber,
                                                                                  request.Patient.Email));
            }
            else
            {
                var resultPatient = await _clinicClient.CreatePatientAsync(request.Patient);

                if (resultPatient == null)
                {
                    throw new ApplicationException("Something went wrong while creating patient!");
                }

                request.PatientAddress.PatientId = resultPatient.Id;

                var resultPatientAddress = await _clinicClient.CreatePatientAddressAsync(request.PatientAddress);

                if (resultPatientAddress == null)
                {
                    throw new ApplicationException("Something went wrong while creating patient's address!");
                }
                
                result = await _mediator.Send(new CreateAppointmentCommand(request.appointDate, resultPatient.Id, request.AttendanceId));
            }

            return result;
        }
    }
}
