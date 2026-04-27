using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using AutoMapper;

namespace ApiRestWorldGaming.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapeo de Equipo a EquipoDto
            CreateMap<Equipo, EquipoDto>();
            CreateMap<EquipoDto, Equipo>();

            // Mapeo de JugadorEquipo a JugadorEquipoDto
            CreateMap<JugadorEquipo, JugadorEquipoDto>();
            CreateMap<JugadorEquipoDto, JugadorEquipo>();

            // Mapeo de EstadisticasJugador a EstadisticasJugadorDto
            CreateMap<EstadisticasJugador, EstadisticasJugadorDto>();
            CreateMap<EstadisticasJugadorDto, EstadisticasJugador>();

            // Mapeo de EstadisticasEquipo a EstadisticasEquipoDto
            CreateMap<EstadisticasEquipo, EstadisticasEquipoDto>();
            CreateMap<EstadisticasEquipoDto, EstadisticasEquipo>();
        }
    }
} 
