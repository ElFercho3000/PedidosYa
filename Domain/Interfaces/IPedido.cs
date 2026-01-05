using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPedido
    {
        Task<IEnumerable<Pedido>> All();
        Task<Pedido?> ObtenerId(Guid id);
        Task Crear(Pedido pedido);
        Task CambiarEstado(Guid idPedido, string estado);
    }
}
