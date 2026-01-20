namespace Dms.Clinic.Contracts.Models
{
    public record BankModel(Guid Id,
                            string Name,
                            string MFI,
                            string OKED,
                            string OKONX,
                            string INN);
}
