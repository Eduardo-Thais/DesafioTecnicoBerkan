using AutoMapper;
using DesafioTecnicoBerkan.Data.Dtos;
using DesafioTecnicoBerkan.Model;

namespace DesafioTecnicoBerkan.Profiles
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile()
        {
            CreateMap<CreateUsuarioDto, Usuario>();
        }
    }
}
