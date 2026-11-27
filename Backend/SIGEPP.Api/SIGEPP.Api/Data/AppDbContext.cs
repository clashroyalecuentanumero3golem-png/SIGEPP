using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ItemPrueba> ItemsPrueba => Set<ItemPrueba>();
    public DbSet<Obra> Obras => Set<Obra>();
    public DbSet<Prevencionista> Prevencionistas => Set<Prevencionista>();
    public DbSet<Trabajador> Trabajadores => Set<Trabajador>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();
    public DbSet<Inspeccion> Inspecciones => Set<Inspeccion>();
    public DbSet<EppInventario> InventarioEpp => Set<EppInventario>();
    public DbSet<MovimientoEpp> MovimientosEpp => Set<MovimientoEpp>();
    public DbSet<DetalleMovimientoEpp> DetallesMovimientoEpp => Set<DetalleMovimientoEpp>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<DetalleMovimientoEpp>()
            .HasOne(d => d.MovimientoEpp)
            .WithMany(m => m.Detalles)
            .HasForeignKey(d => d.IdMovimiento)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DetalleMovimientoEpp>()
            .HasOne(d => d.EppInventario)
            .WithMany(e => e.DetallesMovimiento)
            .HasForeignKey(d => d.IdEpp)
            .OnDelete(DeleteBehavior.Restrict);
    }
}