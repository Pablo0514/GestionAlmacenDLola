using GestionAlmacenDLola.Data;
using GestionAlmacenDLola.Filters;
using GestionAlmacenDLola.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Controllers
{
    [AutorizarRol]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalMateriales = await _context.Materiales.CountAsync(m => m.Estado);
            ViewBag.TotalProveedores = await _context.Proveedores.CountAsync(p => p.Estado);
            ViewBag.TotalIngresos = await _context.IngresosMaterial.CountAsync();
            ViewBag.TotalSalidas = await _context.SalidasMaterial.CountAsync();
            ViewBag.BajoStock = await _context.Materiales
                .Where(m => m.StockActual <= m.StockMinimo && m.Estado)
                .CountAsync();
            ViewBag.UltimosIngresos = await _context.IngresosMaterial
                .Include(i => i.Proveedor)
                .Include(i => i.Usuario)
                .OrderByDescending(i => i.FechaIngreso)
                .Take(5)
                .ToListAsync();
            ViewBag.MaterialesBajoStock = await _context.Materiales
                .Where(m => m.StockActual <= m.StockMinimo && m.Estado)
                .Include(m => m.TipoMaterial)
                .Take(5)
                .ToListAsync();

            var rol = HttpContext.Session.GetString("UsuarioRol");
            if (rol == Roles.Administrador || rol == Roles.JefeAlmacen || rol == Roles.InspectorCalidad)
            {
                var hoy = DateTime.Today;
                var limite = hoy.AddDays(7);
                ViewBag.AlertasCalidad = await _context.DetallesIngreso
                    .CountAsync(d => d.EstadoCalidad != EstadosCalidad.Bueno
                                  || (d.FechaVencimiento != null && d.FechaVencimiento.Value.Date <= limite));
            }

            return View();
        }
    }
}