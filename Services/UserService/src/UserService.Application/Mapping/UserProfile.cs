using AutoMapper;
using UserService.Domain.Entities;

namespace UserService.Application.Mapping;
public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.PersonalAddress, opt => opt.MapFrom(src => src.PersonalAddress))
            .ForMember(dest => dest.CompanyAddress, opt => opt.MapFrom(src => src.CompanyAddress))
            .ForMember(dest => dest.AccountType, opt => opt.MapFrom(src => src.AccountType));
        CreateMap<CreateUserCommand, User>()
            .ForMember(dest => dest.PersonalAddress, opt => opt.MapFrom(src => src.PersonalAddress))
            .ForMember(dest => dest.CompanyAddress, opt => opt.MapFrom(src => src.CompanyAddress));
    }
}