using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // CLIENTE
        public DbSet<Cliente> Clientes { get; set; }

        // REPARTIDOR
        public DbSet<Repartidor> Repartidores { get; set; }

        // ALMACEN
        public DbSet<Almacen> Almacenes { get; set; }

        // PRODUCTO
        public DbSet<Producto> Productos { get; set; }

        // PEDIDO
        public DbSet<Pedido> Pedidos { get; set; }

        // PEDIDO DETALLE
        public DbSet<PedidoDetalle> PedidoDetalles { get; set; }

        // PAGO
        public DbSet<Pago> Pagos { get; set; }

        // NOTIFICACION
        public DbSet<Notificacion> Notificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // RELACIÓN Pedido – PedidoDetalle (1..N)
            modelBuilder.Entity<PedidoDetalle>()
                .HasOne(pd => pd.Pedido)
                .WithMany(p => p.Detalles)
                .HasForeignKey(pd => pd.PedidoId);

            // RELACIÓN Producto – PedidoDetalle (1..N)
            modelBuilder.Entity<PedidoDetalle>()
                .HasOne(pd => pd.Producto)
                .WithMany(p => p.PedidoDetalles)
                .HasForeignKey(pd => pd.ProductoId);

            // RELACIÓN Cliente – Pedido
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId);

            // RELACIÓN Repartidor – Pedido
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Repartidor)
                .WithMany(r => r.Pedidos)
                .HasForeignKey(p => p.RepartidorId);

            // RELACIÓN Pedido – Pago
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Pedido)
                .WithOne(ped => ped.Pago)
                .HasForeignKey<Pago>(p => p.PedidoId);

            // RELACIÓN Pedido – Notificación
            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.Pedido)
                .WithMany(p => p.Notificaciones)
                .HasForeignKey(n => n.PedidoId);
        }
    }
}
