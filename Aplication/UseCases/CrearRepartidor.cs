using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UseCases
{
    public class CrearRepartidor
    {
        private readonly IRepartidor _repartidor;

        public CrearRepartidor(IRepartidor repartidor)
        {
            _repartidor = repartidor;
        }

        public async Task EjecutarAsync(Repartidor repartidor)
        {
            ValidarRepartidor(repartidor);
            await _repartidor.Crear(repartidor);
        }

        private void ValidarRepartidor(Repartidor repartidor)
        {
            if (string.IsNullOrWhiteSpace(repartidor.Nombre))
                throw new ArgumentException("Existe un error en el Nombre");

            if (string.IsNullOrWhiteSpace(repartidor.Telefono))
                throw new ArgumentException("Existe un error en el Teléfono");
        }
    }
}


