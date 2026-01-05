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
    public class CrearAlmacen
    {
        private readonly IAlmacen _almacen;

        public CrearAlmacen(IAlmacen almacen)
        {
            _almacen = almacen;
        }

        public async Task EjecutarAsync(Almacen almacen)
        {
            ValidarAlmacen(almacen);
            await _almacen.Crear(almacen);
        }

        private void ValidarAlmacen(Almacen almacen)
        {
            if (string.IsNullOrWhiteSpace(almacen.Nombre))
                throw new ArgumentException("Error en el nombre del almacén");

            if (string.IsNullOrWhiteSpace(almacen.Direccion))
                throw new ArgumentException("Error en la dirección del almacén");

            if (string.IsNullOrWhiteSpace(almacen.Ciudad))
                throw new ArgumentException("Error en la ciudad del almacén");
        }
    }
}

