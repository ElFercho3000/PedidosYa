using Aplication.DTos;
using AutoMapper;
using Domain.Entities;

namespace Aplication.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // CLIENTE
            CreateMap<Cliente, ClienteDTOs>().ReverseMap();

            // REPARTIDOR
            CreateMap<Repartidor, RepartidorDTOs>().ReverseMap();

            // ALMACEN
            CreateMap<Almacen, AlmacenDTOs>().ReverseMap();

            // PRODUCTO
            CreateMap<Producto, ProductoDTOs>().ReverseMap();

            // PEDIDO
            CreateMap<Pedido, PedidoDTOs>()
                .ForMember(dest => dest.IdCliente, opt => opt.MapFrom(src => src.ClienteId))
                .ForMember(dest => dest.IdRepartidor, opt => opt.MapFrom(src => src.RepartidorId))
                .ForMember(dest => dest.Fecha, opt => opt.MapFrom(src => src.Fecha))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado))
                .ReverseMap();

            // PEDIDO DETALLE
            CreateMap<PedidoDetalle, PedidoDetalleDTOs>()
                .ForMember(dest => dest.PedidoId, opt => opt.MapFrom(src => src.PedidoId))
                .ForMember(dest => dest.ProductoId, opt => opt.MapFrom(src => src.ProductoId))
                .ForMember(dest => dest.Cantidad, opt => opt.MapFrom(src => src.Cantidad))
                .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => src.Subtotal))
                .ReverseMap();

            // PAGO
            CreateMap<Pago, PagoDTOs>()
                .ForMember(dest => dest.PedidoId, opt => opt.MapFrom(src => src.PedidoId))
                .ReverseMap();

            // NOTIFICACION
            CreateMap<Notificacion, NotificacionDTOs>()
                .ForMember(dest => dest.PedidoId, opt => opt.MapFrom(src => src.PedidoId))
                .ReverseMap();
        }
    }
}
