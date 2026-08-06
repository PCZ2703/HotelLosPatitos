using HotelLosPatitos.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelLosPatitos.Data
{
    public partial class HotelLosPatitosContext : IdentityDbContext<ApplicationUser>
    {
        public HotelLosPatitosContext(DbContextOptions<HotelLosPatitosContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Habitacion> Habitaciones { get; set; }
        public virtual DbSet<Reservacion> Reservaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("AspNetUsers");
                entity.Property(u => u.Id).HasMaxLength(128);
                entity.Property(u => u.UserName).HasMaxLength(256).IsRequired();
                entity.Property(u => u.NormalizedUserName).HasMaxLength(256);
                entity.Property(u => u.Email).HasMaxLength(256);
                entity.Property(u => u.NormalizedEmail).HasMaxLength(256);
                entity.Property(u => u.LockoutEnd)
                    .HasColumnName("LockoutEndDateUtc")
                    .HasConversion(
                        valorDominio => valorDominio.HasValue ? valorDominio.Value.UtcDateTime : (DateTime?)null,
                        valorColumna => valorColumna.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(valorColumna.Value, DateTimeKind.Utc)) : (DateTimeOffset?)null);
            });

            modelBuilder.Entity<IdentityRole>(entity =>
            {
                entity.ToTable("AspNetRoles");
                entity.Property(r => r.Id).HasMaxLength(128);
                entity.Property(r => r.Name).HasMaxLength(256).IsRequired();
                entity.Property(r => r.NormalizedName).HasMaxLength(256);
            });

            modelBuilder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("AspNetUserRoles");
                entity.Property(ur => ur.UserId).HasMaxLength(128);
                entity.Property(ur => ur.RoleId).HasMaxLength(128);
            });

            modelBuilder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("AspNetUserClaims");
                entity.Property(uc => uc.UserId).HasMaxLength(128);
            });

            modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("AspNetUserLogins");
                entity.HasKey(ul => new { ul.LoginProvider, ul.ProviderKey, ul.UserId });
                entity.Property(ul => ul.LoginProvider).HasMaxLength(128);
                entity.Property(ul => ul.ProviderKey).HasMaxLength(128);
                entity.Property(ul => ul.UserId).HasMaxLength(128);
                entity.Ignore(ul => ul.ProviderDisplayName);
            });

            modelBuilder.Ignore<IdentityUserToken<string>>();

            modelBuilder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("AspNetRoleClaims");
                entity.Property(rc => rc.RoleId).HasMaxLength(128);
            });

            modelBuilder.Entity<Habitacion>(entity =>
            {
                entity.ToTable("HABITACIONES");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.CodigoDeHabitacion).HasMaxLength(7).IsUnicode(false);
                entity.Property(e => e.NombreDeHabitacion).HasMaxLength(30).IsUnicode(false);
                entity.Property(e => e.Ubicacion).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.EncargadoDeLimpieza).HasMaxLength(100).IsUnicode(false);

                entity.Property(e => e.CostoDeLimpieza).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CostoDeReserva).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.FechaDeRegistro).HasColumnType("datetime");
                entity.Property(e => e.FechaDeModificacion).HasColumnType("datetime");

                entity.Property(e => e.Estado).HasColumnType("bit");
            });

            modelBuilder.Entity<Reservacion>(entity =>
            {
                entity.ToTable("RESERVACIONES");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.NombreDeLaPersona).HasMaxLength(150).IsUnicode(false);
                entity.Property(e => e.Identificacion).HasMaxLength(30).IsUnicode(false);
                entity.Property(e => e.Telefono).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.Correo).HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.Direccion).HasMaxLength(200).IsUnicode(false);

                entity.Property(e => e.MontoTotal).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.FechaNacimiento).HasColumnType("datetime");
                entity.Property(e => e.FechaInicioReserva).HasColumnType("datetime");
                entity.Property(e => e.FechaFinReserva).HasColumnType("datetime");

                entity.Property(e => e.FechaDeRegistro).HasColumnName("FechaDeRegistro").HasColumnType("datetime");

                entity.Property(e => e.IdHabitacion);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}