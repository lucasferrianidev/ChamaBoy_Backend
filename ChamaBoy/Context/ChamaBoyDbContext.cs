using ChamaBoy.Enums;
using ChamaBoy.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace ChamaBoy.Context
{
    public class ChamaBoyDbContext : IdentityDbContext<Usuario>
    {
        public ChamaBoyDbContext(DbContextOptions<ChamaBoyDbContext> options) : base(options) 
        {
        }

        public DbSet<Trampo> Trampos { get; set; }
        public DbSet<UsuarioTrampo> UsuarioTrampo { get; set; }
        public DbSet<PhoneVerification> PhoneVerifications { get; set; }
        public DbSet<Cidade> Cidades { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Trampo>()
                .HasOne(t => t.User)
                .WithMany(u => u.Trampos)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<Trampo>()
                .Property(t => t.StatusTrampo)
                .HasDefaultValue(StatusTrampoEnum.Pendente);

            modelBuilder.Entity<Trampo>()
                .Property(p => p.Diaria)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Trampo>()
                .Property(p => p.TaxaMinima)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Trampo>()
                .Property(p => p.TaxaMaxima)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Trampo>()
                .Property(p => p.HorarioInicio)
                .HasColumnType("time(0)");

            modelBuilder.Entity<Trampo>()
                .Property(p => p.HorarioFim)
                .HasColumnType("time(0)");

            modelBuilder.Entity<Trampo>()
                .Property(p => p.CriadoEm)
                .HasDefaultValueSql("(UTC_TIMESTAMP())");

            modelBuilder.Entity<PhoneVerification>()
                .Property(p => p.CreatedAt)
                .HasDefaultValueSql("(UTC_TIMESTAMP())");

            modelBuilder.Entity<UsuarioTrampo>()
                .HasKey(ut => new { ut.UserId, ut.TrampoId, ut.StatusTrampo });

            // Define os relacionamentos
            modelBuilder.Entity<UsuarioTrampo>()
                .HasOne(ut => ut.Usuario)
                .WithMany(u => u.UsuarioTrampos)
                .HasForeignKey(ut => ut.UserId);

            modelBuilder.Entity<UsuarioTrampo>()
                .HasOne(ut => ut.Trampo)
                .WithMany(t => t.UsuarioTrampo)
                .HasForeignKey(ut => ut.TrampoId);

            modelBuilder.Entity<Cidade>(entity =>
            {
                entity.HasKey(e => e.CodIbge);

                entity.Property(e => e.CodIbge)
                      .ValueGeneratedNever();
            });
        }
    }
}
