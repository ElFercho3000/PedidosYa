using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class ClienteRepositorio : ICliente
    {
        private readonly AppDbContext _context;

        public ClienteRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cliente>> All()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task Crear(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        // ✅ corregido: permite null y elimina warnings
        public async Task<Cliente?> ObtenerId(Guid id)
        {
            return await _context.Clientes.FindAsync(id);
        }
    }
}


