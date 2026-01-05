using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infraestructure.Repositorios
{
    public class NotificacionRepositorio : INotificacion
    {
        private readonly AppDbContext _context;

        public NotificacionRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notificacion>> All()
        {
            return await _context.Notificaciones.ToListAsync();
        }

        public async Task Crear(Notificacion notificacion)
        {
            _context.Notificaciones.Add(notificacion);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Notificacion notificacion)
        {
            _context.Notificaciones.Update(notificacion);
            await _context.SaveChangesAsync();
        }

        public async Task<Notificacion?> ObtenerId(Guid id)
        {
            return await _context.Notificaciones.FindAsync(id);
        }

        // 🔹 Implementación del método de la interfaz
        public async Task Enviar(Notificacion notificacion)
        {
            // Aquí puedes poner la lógica de envío real (email, push, etc.)
            // Por ahora lo guardamos en la base de datos como simulación
            _context.Notificaciones.Add(notificacion);
            await _context.SaveChangesAsync();
        }
    }
}
