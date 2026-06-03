using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DI_Repaso_Filtros.Backend.Modelo;

public partial class TallerlocaldbContext : DbContext
{
    public TallerlocaldbContext()
    {
    }

    public TallerlocaldbContext(DbContextOptions<TallerlocaldbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Mecanico> Mecanicos { get; set; }

    public virtual DbSet<Reparacione> Reparaciones { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=127.0.0.1;port=3306;database=tallerlocaldb;user=root;password=mysql;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.ClienteId).HasName("PRIMARY");
        });

        modelBuilder.Entity<Mecanico>(entity =>
        {
            entity.HasKey(e => e.MecanicoId).HasName("PRIMARY");

            entity.Property(e => e.Activo).HasDefaultValueSql("b'1'");
        });

        modelBuilder.Entity<Reparacione>(entity =>
        {
            entity.HasKey(e => e.ReparacionId).HasName("PRIMARY");

            entity.Property(e => e.Estado).HasDefaultValueSql("'Pendiente'");

            entity.HasOne(d => d.Mecanico).WithMany(p => p.Reparaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reparaciones_ibfk_2");

            entity.HasOne(d => d.Vehiculo).WithMany(p => p.Reparaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reparaciones_ibfk_1");
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.VehiculoId).HasName("PRIMARY");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Vehiculos).HasConstraintName("vehiculos_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
