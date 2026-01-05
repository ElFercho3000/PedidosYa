using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Linq;

namespace Aplication.UseCases
{
    public class CrearPedido
    {
        private readonly IPedido _pedido;

        public CrearPedido(IPedido pedido)
        {
            _pedido = pedido;
        }

        public async Task EjecutarAsync(Pedido pedido)
        {
            ValidarPedido(pedido);
            await _pedido.Crear(pedido);
        }

        private void ValidarPedido(Pedido pedido)
        {
            if (pedido.ClienteId == Guid.Empty)
                throw new ArgumentException("El pedido debe tener un Cliente válido");

            if (pedido.Fecha == default)
                throw new ArgumentException("La fecha del pedido no es válida");

            if (string.IsNullOrWhiteSpace(pedido.Estado))
                throw new ArgumentException("El estado del pedido es obligatorio");

            // si usas repartidor obligatorio
            if (pedido.RepartidorId == Guid.Empty)
                throw new ArgumentException("Debe asignarse un repartidor válido");
        }
    }
}


