using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechStore.Models;

namespace TechStore.Context
{
    public class AplicacionDBContext : IdentityDbContext<AplicationUser>
    {
        public AplicacionDBContext(DbContextOptions<AplicacionDBContext> options)
            : base(options)
        {
        }

   
        public DbSet<Productos> Productos { get; set; }

        public DbSet<Carrito> Carrito { get; set; }

        public DbSet<Factura> Facturas { get; set; }

        public DbSet<FacturaDetalle> FacturaDetalles { get; set; }

        public DbSet<Inventario> Inventario { get; set; }

        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }

        public DbSet<InventarioProducto> InventarioProductos { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Carrito>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Carrito>()
                .HasOne(c => c.Producto)
                .WithMany()
                .HasForeignKey(c => c.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Factura>()
                .HasOne(f => f.Usuario)
                .WithMany()
                .HasForeignKey(f => f.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<FacturaDetalle>()
                .HasOne(fd => fd.Factura)
                .WithMany(f => f.Detalles)
                .HasForeignKey(fd => fd.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<FacturaDetalle>()
                .HasOne(fd => fd.Producto)
                .WithMany()
                .HasForeignKey(fd => fd.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MovimientoInventario>()
                 .HasOne(m => m.Inventario)
                 .WithMany()
                .HasForeignKey(m => m.InventarioId)
                .OnDelete(DeleteBehavior.Cascade);




        }
    }
}
