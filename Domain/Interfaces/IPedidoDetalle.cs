using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPedidoDetalle
    {
        Task<IEnumerable<PedidoDetalle>> All();
        Task<PedidoDetalle?> ObtenerId(Guid id); // ✅ Ahora puede devolver null
        Task Crear(PedidoDetalle detalle);
        Task Actualizar(PedidoDetalle detalle);
    }
}
