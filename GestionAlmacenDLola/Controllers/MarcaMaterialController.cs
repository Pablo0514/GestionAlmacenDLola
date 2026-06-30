using GestionAlmacenDLola.Data;
using GestionAlmacenDLola.Filters;
using GestionAlmacenDLola.Helpers;
using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Controllers
{
    [AutorizarRol(Roles.Administrador)]
    public class MarcaMaterialController : Controller
    {
        private readonly AppDbContext _context;
        public MarcaMaterialController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            return View(await _context.MarcasMaterial.OrderBy(m => m.NombreMarca).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MarcaMaterial marca)
        {
            if (ModelState.IsValid)
            {
                _context.MarcasMaterial.Add(marca);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Marca registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(marca);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var marca = await _context.MarcasMaterial.FindAsync(id);
            if (marca == null) return NotFound();
            return View(marca);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MarcaMaterial marca)
        {
            if (id != marca.IdMarca) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(marca);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Marca actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(marca);
        }

        // Activar / Desactivar (toggle) — reemplaza al antiguo Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var marca = await _context.MarcasMaterial.FindAsync(id);
            if (marca != null)
            {
                marca.Estado = !marca.Estado;
                await _context.SaveChangesAsync();
                TempData["Success"] = marca.Estado ? "Marca activada correctamente." : "Marca desactivada correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}