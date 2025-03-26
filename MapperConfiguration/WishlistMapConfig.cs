using AutoMapper;
using project.DTO.WishListDTO;
using project.Models;

namespace project.MapperConfiguration
{
    public class WishlistMapConfig : Profile
    {
        public WishlistMapConfig()
        {
            // Mapping from Wishlist to WishlistDto and reverse
            CreateMap<wishlist, WishlistDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Wishlisttems))
                .ReverseMap() // Automatically creates the reverse mapping
                .ForMember(dest => dest.wishlistID, opt => opt.Ignore()); // Ignore WishlistID during reverse mapping

            // Mapping from Wishlisttem to WishlistItemDto and reverse
            CreateMap<Wishlisttem, WishlistItemDto>()
                .ReverseMap() // Automatically creates the reverse mapping
                .ForMember(dest => dest.WishlistItemID, opt => opt.Ignore()); // Ignore WishlistItemID during reverse mapping
        }
    }
}