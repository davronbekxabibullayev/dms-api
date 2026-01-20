using Dms.Common.Enums;

namespace Dms.Identity.Api.Models.External
{
    public class ExternalUserInfo
    {
        public ExternalUserInfo()
        {
            ExternalUserPassports = new List<ExternalUserPassport>();
        }
        public string Email { get; set; }

        public string UserName { get; set; }

        public string PhoneNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string MiddleName { get; set; }

        public Gender Gender { get; set; }

        public DateTimeOffset BirthDate { get; set; }

        public string PIN { get; set; }

        public override string ToString()
            => $"External user: UserName: {UserName}, PhoneNumber: {PhoneNumber}, PIN: {PIN}";

        public ICollection<ExternalUserPassport> ExternalUserPassports { get; set; }
    }
}
