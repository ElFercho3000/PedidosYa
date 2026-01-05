using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infraestructure.Repositorios
{
    public class PagoRepositorio : IPago
    {
        private readonly AppDbContext _context;

        public PagoRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pago>> All()
        {
            return await _context.Pagos.ToListAsync();
        }

        // Implementación de Registrar (puede ser igual que Crear)
        public async Task Registrar(Pago pago)
        {
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
        }

        // Implementación de Crear (si quieres mantenerlo, igual que Registrar)
        public async Task Crear(Pago pago)
        {
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Pago pago)
        {
            _context.Pagos.Update(pago);
            await _context.SaveChangesAsync();
        }

        public async Task<Pago?> ObtenerId(Guid id)
        {
            return await _context.Pagos.FindAsync(id);
        }

        // Implementación de CambiarEstado
        public async Task CambiarEstado(Guid idPago, string estado)
        {
            var pago = await _context.Pagos.FindAsync(idPago);
            if (pago == null)
                throw new KeyNotFoundException("Pago no encontrado");

            pago.Estado = estado; // Asegúrate que tu entidad Pago tenga la propiedad Estado
            _context.Pagos.Update(pago);
            await _context.SaveChangesAsync();
        }
    }
}
