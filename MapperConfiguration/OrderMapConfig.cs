using AutoMapper;
using project.DTO.OrderDTO;
using project.DTOS.ShippingDTO;
using project.Models;

namespace project.MapperConfiguration
{
    public class OrderMapConfig : Profile
    {
        public OrderMapConfig()
        {
            // Mapping from Order to OrderDto
            CreateMap<Order, OrderDto>()
.ForMember(dest => dest.OrderID, opt => opt.MapFrom(src => src.OrderID)) // Fix mapping for OrderID
.ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));


            // Reverse mapping from OrderDto to Order (ignore OrderID)
            CreateMap<OrderDto, Order>()
                .ForMember(dest => dest.OrderID, opt => opt.Ignore()) // Ignore OrderID
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.Items));

            // Mapping from OrderItem to OrderItemDto (exclude ImgCover)
            CreateMap<OrderItem, OrderItemDto>();

            // Reverse mapping from OrderItemDto to OrderItem (ignore OrderItemID)
            CreateMap<OrderItemDto, OrderItem>()
                .ForMember(dest => dest.OrderitemId, opt => opt.Ignore()); // Ignore OrderItemID

            CreateMap<Shipping, ShipperDTO>();                     
        }
    }
}