using AgroExport.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgroExport.Persistence.Context
{
    // Heredamos de IdentityDbContext especificando User, Role y el tipo de ID (int)
    public class ApplicationDbContext : IdentityDbContext<User, Role, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Proveedor> Proveedores => Set<Proveedor>();
        public DbSet<Area> Areas => Set<Area>();
        public DbSet<TipoSueldo> TiposSueldo => Set<TipoSueldo>();
        public DbSet<Trabajador> Trabajadores => Set<Trabajador>();

        // Catalogos Sprint 2
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<MaterialAlmacen> MaterialesAlmacen => Set<MaterialAlmacen>();
        public DbSet<Actividad> Actividades => Set<Actividad>();
        public DbSet<Esqueje> Esquejes => Set<Esqueje>();
        public DbSet<Contenedor> Contenedores => Set<Contenedor>();

        // Procesos Core - Sprint 3
        public DbSet<Tareo> Tareos => Set<Tareo>();
        public DbSet<TareoDetalle> TareoDetalles => Set<TareoDetalle>();
        public DbSet<Gasto> Gastos => Set<Gasto>();
        public DbSet<LoteMicropropagacion> LotesMicropropagacion => Set<LoteMicropropagacion>();
        public DbSet<MovimientoAlmacen> MovimientosAlmacen => Set<MovimientoAlmacen>();

        //PARA VERIFICACI�N DE CODIGO CON 6 D�GITOS N�MEROS
        public DbSet<PasswordResetCode> PasswordResetCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // �OBLIGATORIO LLAMAR A LA BASE!

            // Renombrar tablas para que queden limpias en MySQL (Opcional pero recomendado)
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
            modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
            modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");
            modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");
            modelBuilder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");

            // NOTA: He quitado el HasData del usuario aqu�.
            // Migraciones Sprint 3 - Tareo
            modelBuilder.Entity<TareoDetalle>(entity =>
            {
                entity.Property(e => e.CantidadHoras).HasPrecision(18, 2);
                entity.Property(e => e.RendimientoDestajo).HasPrecision(18, 2);
                entity.Property(e => e.CostoTotal).HasPrecision(18, 2);
                entity.Property(e => e.CostoPasaje).HasPrecision(18, 2);
                entity.Property(e => e.CostoAlmuerzo).HasPrecision(18, 2);
                entity.Property(e => e.Tarifa).HasPrecision(18, 2);
            });

            modelBuilder.Entity<Tareo>(entity =>
            {
                entity.Property(e => e.TotalCosto).HasPrecision(18, 2);
                entity.HasOne(e => e.Supervisor).WithMany().HasForeignKey(e => e.SupervisorId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Gasto>(entity =>
            {
                entity.Property(e => e.Cantidad).HasPrecision(18, 2);
                entity.Property(e => e.CostoUnitario).HasPrecision(18, 2);
                entity.Property(e => e.SubTotal).HasPrecision(18, 2);
                entity.Property(e => e.Igv).HasPrecision(18, 2);
                entity.Property(e => e.ImporteTotal).HasPrecision(18, 2);
            });

            // Aplicar Global Query Filter para Soft Delete (Solo obtener activos)
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(AgroExport.Domain.Interfaces.ISoftDeletable).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(
                        ConvertFilterExpression(entityType.ClrType)
                    );
                }
            }
        }

        private static System.Linq.Expressions.LambdaExpression ConvertFilterExpression(Type type)
        {
            var param = System.Linq.Expressions.Expression.Parameter(type, "it");
            var prop = System.Linq.Expressions.Expression.Property(param, nameof(AgroExport.Domain.Interfaces.ISoftDeletable.Activo));
            var condition = System.Linq.Expressions.Expression.Equal(prop, System.Linq.Expressions.Expression.Constant(true));
            return System.Linq.Expressions.Expression.Lambda(condition, param);
        }

        public override int SaveChanges()
        {
            HandleSoftDelete();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            HandleSoftDelete();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void HandleSoftDelete()
        {
            var entries = ChangeTracker.Entries().Where(e => e.State == EntityState.Deleted);
            foreach (var entry in entries)
            {
                if (entry.Entity is AgroExport.Domain.Interfaces.ISoftDeletable softDeletable)
                {
                    entry.State = EntityState.Modified;
                    softDeletable.Activo = false;
                }
            }
        }
    }
}
