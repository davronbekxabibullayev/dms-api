using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Patient
{
    public sealed record CreatePatientCommand(string FirstName,
                                              string LastName,
                                              string MiddleName,
                                              DateTimeOffset BirthDate,
                                              string Email,
                                              string PhoneNumber,
                                              Gender Gender) : ICommand<Guid>;
}
