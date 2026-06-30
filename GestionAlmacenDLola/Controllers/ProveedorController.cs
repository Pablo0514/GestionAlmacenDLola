using GestionAlmacenDLola.Data;
using GestionAlmacenDLola.Filters;
using GestionAlmacenDLola.Helpers;
using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Controllers
{
    [AutorizarRol(Roles.Administrador)]
    public class ProveedorController : Controller
    {
        private readonly AppDbContext _context;
        public ProveedorController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Proveedores.OrderBy(p => p.RazonSocial).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proveedor proveedor)
        {
            if (ModelState.IsValid)
            {
                proveedor.Estado = true;
                _context.Proveedores.Add(proveedor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Proveedor registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(proveedor);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var p = await _context.Proveedores.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Proveedor proveedor)
        {
            if (id != proveedor.IdProveedor) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(proveedor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Proveedor actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(proveedor);
        }

        // Activar / Desactivar (toggle)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var p = await _context.Proveedores.FindAsync(id);
            if (p != null)
            {
                p.Estado = !p.Estado;
                await _context.SaveChangesAsync();
                TempData["Success"] = p.Estado ? "Proveedor activado correctamente." : "Proveedor desactivado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}