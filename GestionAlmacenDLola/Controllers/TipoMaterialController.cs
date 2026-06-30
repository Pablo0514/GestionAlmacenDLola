using GestionAlmacenDLola.Data;
using GestionAlmacenDLola.Filters;
using GestionAlmacenDLola.Helpers;
using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Controllers
{
    [AutorizarRol(Roles.Administrador)]
    public class TipoMaterialController : Controller
    {
        private readonly AppDbContext _context;
        public TipoMaterialController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            return View(await _context.TiposMaterial.OrderBy(t => t.NombreTipo).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TipoMaterial tipo)
        {
            if (ModelState.IsValid)
            {
                _context.TiposMaterial.Add(tipo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Tipo registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(tipo);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var tipo = await _context.TiposMaterial.FindAsync(id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TipoMaterial tipo)
        {
            if (id != tipo.IdTipoMaterial) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(tipo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Tipo actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(tipo);
        }

        // Activar / Desactivar (toggle)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var tipo = await _context.TiposMaterial.FindAsync(id);
            if (tipo != null)
            {
                tipo.Estado = !tipo.Estado;
                await _context.SaveChangesAsync();
                TempData["Success"] = tipo.Estado ? "Tipo activado correctamente." : "Tipo desactivado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}