using Microsoft.EntityFrameworkCore;
using SegurosApi.Models;

namespace SegurosApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Cobertura> Coberturas { get; set; }
        public DbSet<Poliza> Polizas { get; set; }
        public DbSet<PolizaCobertura> PolizaCoberturas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Poliza>(entity =>
            {
                entity.Property(p => p.NumeroPoliza).HasMaxLength(50);
                entity.Property(p => p.FechaEmision).HasColumnType("datetime");
                entity.Property(e => e.FechaInicio).HasColumnType("datetime");
                entity.Property(e => e.FechaFin).HasColumnType("datetime");
                entity.Property(p => p.SumaAsegurada).HasColumnType("decimal(18,2)");
                entity.Property(p => p.PrimaTotal).HasColumnType("decimal(18,2)");

               entity.HasOne(e => e.Cliente).WithMany(c => c.Polizas).HasForeignKey(e => e.ClienteId)
              .OnDelete(DeleteBehavior.Restrict);

                //Evita duplicar vehículo vigente
                entity.HasIndex(p => p.VehiculoId)
                      .IsUnique()
                      .HasFilter("[VehiculoId] IS NOT NULL");

            });

            modelBuilder.Entity<Cobertura>(entity =>
            {
                entity.Property(c => c.Nombre).HasMaxLength(250);
            });

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.Property(e => e.Nombre).HasMaxLength(250);
                entity.Property(e => e.Identificacion).HasMaxLength(20);
                entity.Property(e => e.Direccion).HasMaxLength(250);
                entity.Property(e => e.Telefono).HasMaxLength(20);
                entity.Property(e => e.Celular).HasMaxLength(20);
                entity.Property(e => e.Correo).HasMaxLength(100);
            });

            modelBuilder.Entity<Vehiculo>(entity =>
            {
                entity.Property(e => e.Placa).HasMaxLength(50);
                entity.Property(e => e.Marca).HasMaxLength(100);
                entity.Property(e => e.Modelo).HasMaxLength(50);
                entity.Property(e => e.Color).HasMaxLength(50);
            });


        }
    }
     
 }
