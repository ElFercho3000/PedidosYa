using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTos
{
    public class PedidoDTOs
    {
        public Guid IdCliente { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = string.Empty; // Confirmado, EnCamino, Entregado
        public Guid IdRepartidor { get; set; }
    }
}

