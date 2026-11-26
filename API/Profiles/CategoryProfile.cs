
using API.Dtos;
using API.Models;
using AutoMapper;

namespace API.Profiles
{
    public class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            // tässä määritellään, mistä-> mihin mäppäys tehdään
            // eli pystymme nyt luomaan automapperin avulla automaattisesti
            // AppUser-tyyppisistä instansseista UserDto-tyyppisiä instansseja
            CreateMap<Category, CategoryDto>();
        }
    }
}