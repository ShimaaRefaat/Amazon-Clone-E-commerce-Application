using AutoMapper;
using project.DTO.PaymentDTO;
using project.Models;

namespace project.MapperConfiguration
{
    public class PaymentMapConfig : Profile
    {
        public PaymentMapConfig()
        {
            CreateMap<Payment, AddPaymentDTO>().ReverseMap();
            CreateMap<Payment, UpdatePaymentDTO>().ReverseMap();
            CreateMap<Payment, GetPaymentDTO>().ReverseMap();
        }
    }
}
