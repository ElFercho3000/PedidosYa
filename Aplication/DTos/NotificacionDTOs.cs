using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTos
{
    public class NotificacionDTOs
    {
        public Guid PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string Tipo { get; set; } = string.Empty;
        // Email / Push / SMS
    }
}
