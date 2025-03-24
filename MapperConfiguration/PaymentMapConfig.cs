using AutoMapper;
using project.DTO.PaymentDto;
using project.DTO.TransactionDTO;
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
        }
    }
}
