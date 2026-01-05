using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTos
{
    public class PedidoDetalleDTOs
    {
        public Guid PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

        public Guid ProductoId { get; set; }
        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}
