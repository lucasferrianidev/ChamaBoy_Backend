using AutoMapper;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;

namespace ChamaBoy.Profiles;

public class UsuarioProfile : Profile
{
    public UsuarioProfile()
    {
        CreateMap<CreateUsuarioDto, Usuario>();
    }
}
