using AutoMapper;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Commands.Transaction;
using Dms.Payment.Domain.Queries.Transaction;

namespace Dms.Payment.Api.Application.MappingProfiles
{
    public class TransactionProfile : Profile
    {
        public TransactionProfile()
        {
            CreateMap<CreateTransactionCommand, Domain.Entities.Transaction>();
            CreateMap<UpdateTransactionCommand, Domain.Entities.Transaction>();
            CreateMap<GetTransactionsQuery, TransactionModel>();
        }
    }
}
