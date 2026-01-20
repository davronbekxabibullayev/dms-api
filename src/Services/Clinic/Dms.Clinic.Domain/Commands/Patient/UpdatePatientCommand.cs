using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Patient
{
    public sealed record UpdatePatientCommand(Guid Id,
                                                string FirstName,
                                                string LastName,
                                                string MiddleName,
                                                DateTimeOffset BirthDate,
                                                Gender Gender) : ICommand<Guid>;
}
