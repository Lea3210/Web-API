using AutoMapper;
using DTOs;
using Repositories.Models;

namespace Web_API
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            // The database columns are nchar, so SQL Server pads values with spaces. Remove them from every string.
            ValueTransformers.Add<string>(value => value == null ? null : value.TrimEnd());

            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ReverseMap();
            CreateMap<User, UserDTO>();

            CreateMap<OrderItem, OrderItemDTO>()
                .ForCtorParam(nameof(OrderItemDTO.ProductName), o => o.MapFrom(s => s.Product.Name))
                .ForCtorParam(nameof(OrderItemDTO.Quantity), o => o.MapFrom(s => s.Quuantity ?? 0))
                .ForCtorParam(nameof(OrderItemDTO.Price), o => o.MapFrom(s => s.Product.Price));
            CreateMap<Order, OrderDTO>()
                .ForCtorParam(nameof(OrderDTO.UserName), o => o.MapFrom(s => s.User.FirstName))
                .ForCtorParam(nameof(OrderDTO.Items), o => o.MapFrom(s => s.OrderItems));
            CreateMap<OrderItemPostDTO, OrderItem>()
                .ForMember(d => d.Quuantity, o => o.MapFrom(s => s.Quantity));
            CreateMap<OrderPostDTO, Order>()
                .ForMember(d => d.OrderItems, o => o.MapFrom(s => s.Items));
        }
    }
}
