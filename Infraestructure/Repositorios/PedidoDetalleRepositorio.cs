using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infraestructure.Repositorios
{
    public class PedidoDetalleRepositorio : IPedidoDetalle
    {
        private readonly AppDbContext _context;

        public PedidoDetalleRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PedidoDetalle>> All()
        {
            return await _context.PedidoDetalles.ToListAsync();
        }

        public async Task Crear(PedidoDetalle detalle)
        {
            _context.PedidoDetalles.Add(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(PedidoDetalle detalle)
        {
            _context.PedidoDetalles.Update(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task<PedidoDetalle?> ObtenerId(Guid id)
        {
            // FindAsync devuelve null si no encuentra el registro
            return await _context.PedidoDetalles.FindAsync(id);
        }
    }
}
