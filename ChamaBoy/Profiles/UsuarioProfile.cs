using AutoMapper;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;

namespace ChamaBoy.Profiles;

public class UsuarioProfile : Profile
{
    public UsuarioProfile()
    {
        CreateMap<CreateUsuarioDto, Usuario>();
        CreateMap<CreateUserDto, Usuario>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.PhoneNumber.ToString()));

    }
}
