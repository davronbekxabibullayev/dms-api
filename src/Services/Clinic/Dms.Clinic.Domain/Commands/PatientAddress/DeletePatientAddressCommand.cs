using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.PatientAddress
{
    public sealed record DeletePatientAddressCommand(Guid Id) : ICommand<bool>;
}
