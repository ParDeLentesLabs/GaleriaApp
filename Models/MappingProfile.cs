using AutoMapper;
using Galeria.App.Models.Domain;
using Galeria.App.Models.DTOs;

namespace Galeria.App.Models
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Piso mappings
            CreateMap<Piso, PisoDto>();
            CreateMap<CreatePisoDto, Piso>();
            CreateMap<UpdatePisoDto, Piso>();

            // Grupo mappings
            CreateMap<Grupo, GrupoDto>();
            CreateMap<CreateGrupoDto, Grupo>();
            CreateMap<UpdateGrupoDto, Grupo>();

            // Padron mappings
            CreateMap<Padron, PadronDto>();
            CreateMap<CreatePadronDto, Padron>();
            CreateMap<UpdatePadronDto, Padron>();

            // CtaCte mappings
            CreateMap<CtaCte, CtaCteDto>();
            CreateMap<CreateCtaCteDto, CtaCte>();
            CreateMap<UpdateCtaCteDto, CtaCte>();

            // Movimiento mappings
            CreateMap<Movimiento, MovimientoDto>();
            CreateMap<CreateMovimientoDto, Movimiento>();
            CreateMap<UpdateMovimientoDto, Movimiento>();

            // Comprobante mappings
            CreateMap<Comprobante, ComprobanteDto>();
            CreateMap<CreateComprobanteDto, Comprobante>();
            CreateMap<UpdateComprobanteDto, Comprobante>();
        }
    }
}
