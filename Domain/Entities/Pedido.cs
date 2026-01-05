using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Pedido
    {
        public Guid Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string Estado { get; set; } = "Pendiente";
        // Pendiente / Preparando / EnCamino / Entregado / Cancelado

        public Guid ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public Guid? RepartidorId { get; set; }
        public Repartidor? Repartidor { get; set; }

        public ICollection<PedidoDetalle> Detalles { get; set; } = new List<PedidoDetalle>();

        // 🔹 Propiedades que faltaban
        public Pago? Pago { get; set; }            // Relación 1:1
        public ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>(); // Relación 1:N
    }

}

