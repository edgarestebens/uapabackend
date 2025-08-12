using AutoMapper;
using uapabackend.DTOs;
using uapabackend.Entidades;

namespace uapabackend.Utilidades
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
           CreateMap<Tlugar, TlugarDTO>();
          
        }
    }
}
