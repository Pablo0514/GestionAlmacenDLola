using GestionAlmacenDLola.Data;
using GestionAlmacenDLola.Filters;
using GestionAlmacenDLola.Helpers;
using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Controllers
{
    [AutorizarRol(Roles.Administrador, Roles.JefeAlmacen, Roles.InspectorCalidad)]
    public class CalidadController : Controller
    {
        private readonly AppDbContext _context;
        public CalidadController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index(string filtro = "todos")
        {
            var hoy = DateTime.Today;
            var limiteAlerta = hoy.AddDays(7);

            // Solo nos interesan lotes con vencimiento asignado, o ya clasificados manualmente
            var lotes = await _context.DetallesIngreso
                .Include(d => d.Material)
                .Include(d => d.IngresoMaterial)
                    .ThenInclude(i => i!.Proveedor)
                .Where(d => d.FechaVencimiento != null || d.EstadoCalidad != EstadosCalidad.Bueno)
                .ToListAsync();

            var etiquetas = lotes.ToDictionary(
                d => d.IdDetalleIngreso,
                d => CalcularEtiqueta(d, hoy, limiteAlerta));

            ViewBag.Etiquetas = etiquetas;
            ViewBag.FiltroActual = filtro;
            ViewBag.TotalGeneral = lotes.Count;
            ViewBag.TotalVencidos = etiquetas.Values.Count(e => e == EstadosCalidad.Vencido);
            ViewBag.TotalPorVencer = etiquetas.Values.Count(e => e == EstadosCalidad.PorVencer);
            ViewBag.TotalDanados = etiquetas.Values.Count(e => e == EstadosCalidad.Danado);

            var modelo = (filtro switch
            {
                "vencidos" => lotes.Where(d => etiquetas[d.IdDetalleIngreso] == EstadosCalidad.Vencido),
                "porvencer" => lotes.Where(d => etiquetas[d.IdDetalleIngreso] == EstadosCalidad.PorVencer),
                "danados" => lotes.Where(d => etiquetas[d.IdDetalleIngreso] == EstadosCalidad.Danado),
                _ => lotes.AsEnumerable()
            })
            .OrderBy(d => d.FechaVencimiento ?? DateTime.MaxValue)
            .ToList();

            return View(modelo);
        }

        // Solo Admin/Inspector clasifican — el Jefe de Almacén puede VER pero no juzgar calidad
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(Roles.Administrador, Roles.InspectorCalidad)]
        public async Task<IActionResult> MarcarEstado(int id, string estado, string filtroActual = "todos")
        {
            if (!EstadosCalidad.Asignables.Contains(estado))
                return BadRequest();

            var detalle = await _context.DetallesIngreso.FindAsync(id);
            if (detalle != null)
            {
                detalle.EstadoCalidad = estado;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Lote #{detalle.IdDetalleIngreso} clasificado como: {estado}";
            }
            return RedirectToAction(nameof(Index), new { filtro = filtroActual });
        }

        private static string CalcularEtiqueta(DetalleIngreso d, DateTime hoy, DateTime limiteAlerta)
        {
            if (d.EstadoCalidad == EstadosCalidad.Danado) return EstadosCalidad.Danado;
            if (d.EstadoCalidad == EstadosCalidad.Vencido) return EstadosCalidad.Vencido;

            if (d.FechaVencimiento.HasValue)
            {
                if (d.FechaVencimiento.Value.Date < hoy) return EstadosCalidad.Vencido;
                if (d.FechaVencimiento.Value.Date <= limiteAlerta) return EstadosCalidad.PorVencer;
            }
            return EstadosCalidad.Bueno;
        }
    }
}
