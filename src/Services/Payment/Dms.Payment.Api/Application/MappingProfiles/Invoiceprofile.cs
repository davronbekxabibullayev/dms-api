using AutoMapper;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Commands.Invoice;
using Dms.Payment.Domain.Queries.Invoice;

namespace Dms.Payment.Api.Application.MappingProfiles
{
    public class InvoiceProfile : Profile
    {
        public InvoiceProfile()
        {
            CreateMap<CreateInvoiceCommand, Domain.Entities.Invoice>();
            CreateMap<UpdateInvoiceCommand, Domain.Entities.Invoice>();
            CreateMap<GetInvoicesQuery, InvoiceModel>();
        }
    }
}