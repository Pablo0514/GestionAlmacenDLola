using GestionAlmacenDLola.Helpers;
using GestionAlmacenDLola.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<MarcaMaterial> MarcasMaterial { get; set; }
        public DbSet<TipoMaterial> TiposMaterial { get; set; }
        public DbSet<Presentacion> Presentaciones { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Material> Materiales { get; set; }
        public DbSet<IngresoMaterial> IngresosMaterial { get; set; }
        public DbSet<DetalleIngreso> DetallesIngreso { get; set; }
        public DbSet<SalidaMaterial> SalidasMaterial { get; set; }
        public DbSet<DetalleSalida> DetallesSalida { get; set; }
        public DbSet<PedidoMaterial> PedidosMaterial { get; set; }
        public DbSet<DetallePedido> DetallesPedido { get; set; }
        public DbSet<Reporte> Reportes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /*Blindaje de integridad referencial
            Por defecto EF Core hace Cascade en FK obligatorias. Eso significa que
            borrar una Marca borraría en cascada TODOS sus Materiales, o borrar un
            Usuario borraría todo su historial de Ingresos/Salidas/Pedidos.
            Lo bloqueamos a nivel de base de datos (defensa en profundidad), aunque
            la lógica de aplicación ya lo impida.*/
            modelBuilder.Entity<Material>()
                .HasOne(m => m.MarcaMaterial).WithMany(x => x.Materiales)
                .HasForeignKey(m => m.IdMarca).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Material>()
                .HasOne(m => m.TipoMaterial).WithMany(x => x.Materiales)
                .HasForeignKey(m => m.IdTipoMaterial).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Material>()
                .HasOne(m => m.Presentacion).WithMany(x => x.Materiales)
                .HasForeignKey(m => m.IdPresentacion).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IngresoMaterial>()
                .HasOne(i => i.Usuario).WithMany(u => u.IngresosMaterial)
                .HasForeignKey(i => i.IdUsuario).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IngresoMaterial>()
                .HasOne(i => i.Proveedor).WithMany(p => p.IngresosMaterial)
                .HasForeignKey(i => i.IdProveedor).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SalidaMaterial>()
                .HasOne(s => s.Usuario).WithMany(u => u.SalidasMaterial)
                .HasForeignKey(s => s.IdUsuario).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PedidoMaterial>()
                .HasOne(p => p.Usuario).WithMany(u => u.PedidosMaterial)
                .HasForeignKey(p => p.IdUsuario).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reporte>()
                .HasOne(r => r.Usuario).WithMany(u => u.Reportes)
                .HasForeignKey(r => r.IdUsuario).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleIngreso>()
                .HasOne(d => d.Material).WithMany(m => m.DetallesIngreso)
                .HasForeignKey(d => d.IdMaterial).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleSalida>()
                .HasOne(d => d.Material).WithMany(m => m.DetallesSalida)
                .HasForeignKey(d => d.IdMaterial).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetallePedido>()
                .HasOne(d => d.Material).WithMany(m => m.DetallesPedido)
                .HasForeignKey(d => d.IdMaterial).OnDelete(DeleteBehavior.Restrict);

            // Control de Calidad: valor por defecto a nivel de BD
             /*Así, si ya tienes lotes registrados antes de este cambio, la migración
               les asigna "Bueno" automáticamente en lugar de fallar por columna
               NOT NULL sin valor para las filas existentes*/
            modelBuilder.Entity<DetalleIngreso>()
                .Property(d => d.EstadoCalidad)
                .HasDefaultValue(EstadosCalidad.Bueno);

            // ── Seed ──
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                IdUsuario = 1,
                Nombre = "Admin",
                Apellido = "Sistema",
                Correo = "admin@dlola.com",
                Clave = "admin123",
                Estado = true,
                Rol = Roles.Administrador
            });

            modelBuilder.Entity<MarcaMaterial>().HasData(
                new MarcaMaterial { IdMarca = 1, NombreMarca = "Sin Marca", Estado = true }
            );

            modelBuilder.Entity<TipoMaterial>().HasData(
                new TipoMaterial { IdTipoMaterial = 1, NombreTipo = "Insumo", Descripcion = "Material de uso directo en producción", Estado = true },
                new TipoMaterial { IdTipoMaterial = 2, NombreTipo = "Empaque", Descripcion = "Material de empaque y presentación", Estado = true }
            );

            modelBuilder.Entity<Presentacion>().HasData(
                new Presentacion { IdPresentacion = 1, NombrePresentacion = "Kilogramo (kg)", Descripcion = "Medida en kilogramos", Estado = true },
                new Presentacion { IdPresentacion = 2, NombrePresentacion = "Litro (L)", Descripcion = "Medida en litros", Estado = true },
                new Presentacion { IdPresentacion = 3, NombrePresentacion = "Unidad", Descripcion = "Medida por unidad", Estado = true }
            );
        }
    }
}