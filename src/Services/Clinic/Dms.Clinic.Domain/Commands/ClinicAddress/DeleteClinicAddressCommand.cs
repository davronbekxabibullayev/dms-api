using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicAddress
{
    public sealed record DeleteClinicAddressCommand(Guid Id) : ICommand<bool>;
}
