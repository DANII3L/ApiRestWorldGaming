using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Models.Enums;
using AutoMapper;

namespace ApiRestWorldGaming.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapeo para el registro de un nuevo usuario (Persona)
            CreateMap<UsuarioCreateDto, Persona>();

            CreateMap<UsuarioCreateDto, Usuario>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => (RolTipo)src.Rol));

            CreateMap<UsuarioCreateDto, Contacto>()
                .ForMember(dest => dest.TipoContacto, opt => opt.MapFrom(src => "Correo Electronico"))
                .ForMember(dest => dest.Valor, opt => opt.MapFrom(src => src.Correo))
                .ForMember(dest => dest.EsPrincipal, opt => opt.MapFrom(src => true));

            // Mapeos para Entidad
            CreateMap<EntidadCreateDto, Entidad>();
            CreateMap<Entidad, EntidadResponseDto>();

            // Mapeos para Persona
            CreateMap<PersonaCreateDto, Persona>();
            CreateMap<Persona, PersonaResponseDto>();

            // Mapeos para Empresa
            CreateMap<EmpresaCreateDto, Empresa>();
            CreateMap<Empresa, EmpresaResponseDto>();

            // Mapeos para ClientePersona
            CreateMap<object, ClientePersona>();
        }
    }
} 
