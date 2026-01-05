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
    public class CrearCliente
    {
        private readonly ICliente _cliente;

        public CrearCliente(ICliente cliente)
        {
            _cliente = cliente;
        }

        public async Task EjecutarAsync(Cliente cliente)
        {
            ValidarCliente(cliente);
            await _cliente.Crear(cliente);
        }

        private void ValidarCliente(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new ArgumentException("Error en el Nombre");

            if (string.IsNullOrWhiteSpace(cliente.Apellido))
                throw new ArgumentException("Error en el Apellido");

            if (string.IsNullOrWhiteSpace(cliente.Email))
                throw new ArgumentException("Error en la Dirección");

            if (string.IsNullOrWhiteSpace(cliente.Telefono))
                throw new ArgumentException("Error en el Telefino");
        }
    }
}
