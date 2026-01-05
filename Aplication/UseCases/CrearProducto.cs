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
    public class CrearProducto
    {
        private readonly IProducto _producto;

        public CrearProducto(IProducto producto)
        {
            _producto = producto;
        }

        public async Task EjecutarAsync(Producto producto)
        {
            ValidarProducto(producto);
            await _producto.Crear(producto);
        }

        private void ValidarProducto(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException("Error en el Nombre del producto");

            if (producto.Precio <= 0)
                throw new ArgumentException("Precio inválido");

            if (producto.Stock < 0)
                throw new ArgumentException("Stock no válido");
        }
    }
}

