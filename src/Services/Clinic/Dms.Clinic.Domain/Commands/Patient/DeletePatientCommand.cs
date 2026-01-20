using Dms.Common.Abstractions.Mediator;
namespace Dms.Clinic.Domain.Commands.Patient
{
    public sealed record DeletePatientCommand(Guid Id) : ICommand<bool>;
}
