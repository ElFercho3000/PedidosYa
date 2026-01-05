using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPago
    {
        Task Registrar(Pago pago);
        Task CambiarEstado(Guid idPago, string estado);
        Task Crear(Pago pago);
    }
}
