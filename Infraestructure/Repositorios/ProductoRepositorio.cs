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
    public class ProductoRepositorio : IProducto
    {
        private readonly AppDbContext _context;

        public ProductoRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Producto>> All()
        {
            return await _context.Productos.ToListAsync();
        }

        public async Task<Producto?> ObtenerId(Guid id)
        {
            return await _context.Productos.FindAsync(id);
        }

        public async Task Crear(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        // ✅ NUEVO: verificar stock
        public async Task<bool> VerificarStock(Guid idProducto, int cantidad)
        {
            var producto = await _context.Productos.FindAsync(idProducto);

            if (producto == null)
                return false;

            return producto.Stock >= cantidad;
        }
    }
}
