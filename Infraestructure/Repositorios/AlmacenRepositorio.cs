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
    public class AlmacenRepositorio : IAlmacen
    {
        private readonly AppDbContext _context;

        public AlmacenRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Almacen>> All()
        {
            return await _context.Almacenes.ToListAsync();
        }

        public async Task Crear(Almacen almacen)
        {
            _context.Almacenes.Add(almacen);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Almacen almacen)
        {
            _context.Almacenes.Update(almacen);
            await _context.SaveChangesAsync();
        }

        public async Task<Almacen?> ObtenerId(Guid id)
        {
            return await _context.Almacenes.FindAsync(id);
        }

        // ✅ NUEVO: obtener almacén más cercano por ciudad
        public async Task<Almacen?> ObtenerMasCercano(string ciudad)
        {
            return await _context.Almacenes
                                 .Where(a => a.Ciudad == ciudad)
                                 .FirstOrDefaultAsync();
        }
    }
}
