using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Pago
    {
        public Guid Id { get; set; }
        public Guid PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

        public decimal Monto { get; set; }
        public string Metodo { get; set; } = string.Empty;
        // tarjeta / qr / efectivo

        public string Estado { get; set; } = "Pendiente";
        // Pendiente / Aprobado / Rechazado

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}

