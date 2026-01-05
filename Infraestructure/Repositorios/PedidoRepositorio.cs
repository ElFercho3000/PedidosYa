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
    public class PedidoRepositorio : IPedido
    {
        private readonly AppDbContext _context;

        public PedidoRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pedido>> All()
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .ToListAsync();
        }

        public async Task<Pedido?> ObtenerId(Guid id)
        {
            return await _context.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task Crear(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }

        // ✅ NUEVO: cambiar estado del pedido
        public async Task CambiarEstado(Guid id, string nuevoEstado)
        {
            var pedido = await _context.Pedidos.FindAsync(id);

            if (pedido == null)
                return;

            pedido.Estado = nuevoEstado;

            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }
    }
}
