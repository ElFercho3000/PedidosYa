using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IRepartidor
    {
        Task<IEnumerable<Repartidor>> Disponibles();
        Task<Repartidor?> ObtenerId(Guid id);
        Task Crear(Repartidor repartidor);
        Task MarcarDisponible(Guid id, bool disponible);
    }
}

