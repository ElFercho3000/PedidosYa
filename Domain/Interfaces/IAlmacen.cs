using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IAlmacen
    {
        Task<IEnumerable<Almacen>> All();
        Task<Almacen?> ObtenerId(Guid id);
        Task Crear(Almacen almacen);
        Task Actualizar(Almacen almacen);
        Task<Almacen?> ObtenerMasCercano(string ciudad);
    }
}

