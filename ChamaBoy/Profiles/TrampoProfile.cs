using AutoMapper;
using ChamaBoy.Context;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;

namespace ChamaBoy.Profiles;

public class TrampoProfile : Profile
{
    public TrampoProfile()
    {
        CreateMap<CreateTrampoDto, Trampo>()
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.DataDoTrampo));

        CreateMap<Trampo, ReadTrampoDto>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.StatusTrampo.ToString()))
            .ForMember(dest => dest.DataDoTrampo, opt => opt.MapFrom(src => src.Data))
            .ForMember(dest => dest.UserIdAceitou, opt => opt.MapFrom(src => src.UsuarioTrampo.OrderByDescending(x => x.Data).FirstOrDefault(x => x.StatusTrampo == Enums.StatusTrampoEnum.Aceito).UserId))
            .ForMember(dest => dest.UserNameAceitou, opt => opt.MapFrom(src => src.UsuarioTrampo.OrderByDescending(x => x.Data).FirstOrDefault(x => x.StatusTrampo == Enums.StatusTrampoEnum.Aceito).Usuario.Name));
    }
}
