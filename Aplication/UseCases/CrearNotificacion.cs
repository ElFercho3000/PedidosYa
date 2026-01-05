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
    public class CrearNotificacion
    {
        private readonly INotificacion _notificacion;

        public CrearNotificacion(INotificacion notificacion)
        {
            _notificacion = notificacion;
        }

        public async Task EjecutarAsync(Notificacion notificacion)
        {
            ValidarNotificacion(notificacion);
            await _notificacion.Crear(notificacion);
        }

        private void ValidarNotificacion(Notificacion notificacion)
        {
            if (notificacion.PedidoId == Guid.Empty)
                throw new ArgumentException("La notificación debe pertenecer a un pedido válido");

            if (string.IsNullOrWhiteSpace(notificacion.Mensaje))
                throw new ArgumentException("El mensaje no puede estar vacío");

            if (string.IsNullOrWhiteSpace(notificacion.Tipo))
                throw new ArgumentException("Debe especificar el tipo de notificación");

            if (notificacion.Fecha == default)
                throw new ArgumentException("La fecha de la notificación es inválida");
        }
    }
}

