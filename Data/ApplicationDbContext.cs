using MareaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MareaApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Orden> Ordenes { get; set; }
    public DbSet<DetalleOrden> DetallesOrden { get; set; }
    public DbSet<Pago> Pagos { get; set; }
    public DbSet<Caja> Cajas { get; set; }
    public DbSet<Retiro> Retiros { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // 1. Ninguna relación borra en cascada.
        //    Usuarios, productos, cajas y pagos nunca se borran físicamente,
        //    y así se protege el historial de ventas.
        foreach (var entidad in builder.Model.GetEntityTypes())
        {
            foreach (var llaveForanea in entidad.GetForeignKeys())
            {
                llaveForanea.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        // 2. Única excepción: al borrar una orden sin cobrar 
        //    se borran también sus productos.
        builder.Entity<DetalleOrden>()
            .HasOne(d => d.Orden)
            .WithMany(o => o.Detalles)
            .HasForeignKey(d => d.OrdenId)
            .OnDelete(DeleteBehavior.Cascade);

        // 3. Solo puede haber una caja abierta a la vez.
        builder.Entity<Caja>()
            .HasIndex(c => c.Estado)
            .IsUnique()
            .HasFilter("[Estado] = 'abierta'");
    }
}
