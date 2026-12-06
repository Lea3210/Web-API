using AutoMapper;
using DTOs;
using Repositories.Models;

namespace Web_API
{
    public class Mapper : Profile
    {
        protected Mapper()
        {
            CreateMap<Category, CategoryDTO>().ReverseMap();
            //CreateMap<Order, >().ReverseMap();
            CreateMap<Product, ProductDTO>().ReverseMap();
           
        }
    }
    }
