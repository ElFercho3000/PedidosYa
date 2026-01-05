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
    public class CrearPago
    {
        private readonly IPago _pago;

        public CrearPago(IPago pago)
        {
            _pago = pago;
        }

        public async Task EjecutarAsync(Pago pago)
        {
            ValidarPago(pago);
            await _pago.Crear(pago);
        }

        private void ValidarPago(Pago pago)
        {
            if (pago.PedidoId == Guid.Empty)
                throw new ArgumentException("El pago debe estar asociado a un pedido válido");

            if (pago.Monto <= 0)
                throw new ArgumentException("El monto del pago es inválido");

            if (string.IsNullOrWhiteSpace(pago.Metodo))
                throw new ArgumentException("Debe especificarse un método de pago");

            if (string.IsNullOrWhiteSpace(pago.Estado))
                throw new ArgumentException("El estado del pago es obligatorio");

            if (pago.Fecha == default)
                throw new ArgumentException("La fecha del pago es inválida");
        }
    }
}


