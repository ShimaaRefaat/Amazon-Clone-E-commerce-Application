using AutoMapper;
using project.DTOS.PaymentDto;
using project.DTOS.TransactionDTO;
using project.Models;

namespace project.MapperConfiguration
{
    public class PaymentMapConfig : Profile
    {
        public PaymentMapConfig()
        {
            CreateMap<Payment, PaymentDto>().ReverseMap();
            CreateMap<CreatePaymentDto, Payment>();
            CreateMap<Transaction, TransactionDto>().ReverseMap();
            CreateMap<UpdatePaymentDto, Payment>();
        }
    }
}
