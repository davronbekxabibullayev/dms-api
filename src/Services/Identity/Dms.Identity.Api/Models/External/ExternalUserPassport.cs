namespace Dms.Identity.Api.Models.External
{
    public class ExternalUserPassport
    {
        public string Number { get; set; }
        public string Authority { get; set; }
        public DateTimeOffset IssueDate { get; set; }
        public DateTimeOffset ExpireDate { get; set; }
    }
}
