using GestionAlmacenDLola.Data;
using GestionAlmacenDLola.Filters;
using GestionAlmacenDLola.Helpers;
using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Controllers
{
    [AutorizarRol(Roles.Administrador)]
    public class PresentacionController : Controller
    {
        private readonly AppDbContext _context;
        public PresentacionController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Presentaciones.OrderBy(p => p.NombrePresentacion).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Presentacion presentacion)
        {
            if (ModelState.IsValid)
            {
                _context.Presentaciones.Add(presentacion);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Presentación registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(presentacion);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var p = await _context.Presentaciones.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Presentacion presentacion)
        {
            if (id != presentacion.IdPresentacion) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(presentacion);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Presentación actualizada.";
                return RedirectToAction(nameof(Index));
            }
            return View(presentacion);
        }

        // Activar / Desactivar (toggle)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var p = await _context.Presentaciones.FindAsync(id);
            if (p != null)
            {
                p.Estado = !p.Estado;
                await _context.SaveChangesAsync();
                TempData["Success"] = p.Estado ? "Presentación activada correctamente." : "Presentación desactivada correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}