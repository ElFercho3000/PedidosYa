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
    public class RepartidorRepositorio : IRepartidor
    {
        private readonly AppDbContext _context;

        public RepartidorRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Repartidor>> All()
        {
            return await _context.Repartidores.ToListAsync();
        }

        public async Task<Repartidor?> ObtenerId(Guid id)
        {
            return await _context.Repartidores.FindAsync(id);
        }

        public async Task Crear(Repartidor repartidor)
        {
            _context.Repartidores.Add(repartidor);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Repartidor repartidor)
        {
            _context.Repartidores.Update(repartidor);
            await _context.SaveChangesAsync();
        }

        // ✅ NUEVO – listar solo disponibles
        public async Task<IEnumerable<Repartidor>> Disponibles()
        {
            return await _context.Repartidores
                                 .Where(r => r.Disponible == true)
                                 .ToListAsync();
        }

        // ✅ NUEVO – cambiar estado disponible/no disponible
        public async Task MarcarDisponible(Guid id, bool disponible)
        {
            var repartidor = await _context.Repartidores.FindAsync(id);

            if (repartidor == null)
                return;

            repartidor.Disponible = disponible;

            _context.Repartidores.Update(repartidor);
            await _context.SaveChangesAsync();
        }
    }
}
