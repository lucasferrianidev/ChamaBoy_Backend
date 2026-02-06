using AutoMapper;
using ChamaBoy.Context;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;

namespace ChamaBoy.Profiles;

public class CidadeProfile : Profile
{
    public CidadeProfile()
    {
        CreateMap<Cidade, ReadCidadeDto>();
    }
}
