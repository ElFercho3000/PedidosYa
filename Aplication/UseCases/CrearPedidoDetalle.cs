using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;
using System;

namespace Aplication.UseCases
{
    public class CrearPedidoDetalle
    {
        private readonly IPedidoDetalle _pedidoDetalle;

        public CrearPedidoDetalle(IPedidoDetalle pedidoDetalle)
        {
            _pedidoDetalle = pedidoDetalle;
        }

        public async Task EjecutarAsync(PedidoDetalle detalle)
        {
            ValidarPedidoDetalle(detalle);
            await _pedidoDetalle.Crear(detalle);
        }

        private void ValidarPedidoDetalle(PedidoDetalle detalle)
        {
            if (detalle.PedidoId == Guid.Empty)
                throw new ArgumentException("El detalle debe pertenecer a un pedido válido");

            if (detalle.ProductoId == Guid.Empty)
                throw new ArgumentException("El producto es inválido");

            if (detalle.Cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero");

            if (detalle.Subtotal < 0)
                throw new ArgumentException("El subtotal no puede ser negativo");
        }
    }
}
