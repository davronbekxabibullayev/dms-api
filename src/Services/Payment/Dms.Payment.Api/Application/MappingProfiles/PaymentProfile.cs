using AutoMapper;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Commands.Payment;
using Dms.Payment.Domain.Queries.Payment;

namespace Dms.Payment.Api.Application.MappingProfiles
{
    public class PaymentProfile : Profile
    {
        public PaymentProfile()
        {
            CreateMap<CreatePaymentCommand, Domain.Entities.Payment>();
            CreateMap<UpdatePaymentCommand, Domain.Entities.Payment>();
            CreateMap<GetPaymentsQuery, PaymentModel>();
        }
    }
}
