using GestionAlmacenDLola.Data;
using GestionAlmacenDLola.Filters;
using GestionAlmacenDLola.Helpers;
using GestionAlmacenDLola.Models;
using GestionAlmacenDLola.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Controllers
{
    [AutorizarRol(Roles.Administrador, Roles.JefeAlmacen)]
    public class SalidaMaterialController : Controller
    {
        private readonly AppDbContext _context;
        public SalidaMaterialController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var salidas = await _context.SalidasMaterial
                .Include(s => s.Usuario)
                .Include(s => s.DetallesSalida)
                .OrderByDescending(s => s.FechaSalida)
                .ToListAsync();
            return View(salidas);
        }

        public async Task<IActionResult> Create(int? materialId = null)
        {
            var vm = new SalidaMaterialViewModel
            {
                Materiales = new SelectList(
                    await _context.Materiales.Where(m => m.Estado && m.StockActual > 0).ToListAsync(),
                    "IdMaterial", "Nombre")
            };

            // Calidad: pre-llenamos área destino
            // dejamos el material listo para seleccionarse en la primera fila.
            if (materialId.HasValue)
            {
                vm.SalidaMaterial.AreaDestino = "Merma / Producto No Conforme";
                ViewBag.MaterialPreseleccionado = materialId.Value;
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SalidaMaterialViewModel vm)
        {
            ModelState.Remove("SalidaMaterial.Usuario");
            if (vm.Detalles == null || !vm.Detalles.Any())
                ModelState.AddModelError("", "Debe agregar al menos un material a la salida.");

            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var usuarioId = HttpContext.Session.GetInt32("UsuarioId")!.Value;
                    vm.SalidaMaterial.IdUsuario = usuarioId;
                    vm.SalidaMaterial.FechaSalida = DateTime.Now;
                    // Validar stock suficiente
                    foreach (var det in vm.Detalles!)
                    {
                        var mat = await _context.Materiales.FindAsync(det.IdMaterial);
                        if (mat == null || mat.StockActual < det.Cantidad)
                        {
                            ModelState.AddModelError("",
                                $"Stock insuficiente para '{mat?.Nombre ?? "material desconocido"}'. " +
                                $"Stock actual: {mat?.StockActual ?? 0}.");
                            await transaction.RollbackAsync();
                            vm.Materiales = new SelectList(
                                await _context.Materiales.Where(m => m.Estado && m.StockActual > 0).ToListAsync(),
                                "IdMaterial", "Nombre");
                            return View(vm);
                        }
                    }
                    _context.SalidasMaterial.Add(vm.SalidaMaterial);
                    await _context.SaveChangesAsync();
                    foreach (var det in vm.Detalles!)
                    {
                        det.IdSalida = vm.SalidaMaterial.IdSalida;
                        _context.DetallesSalida.Add(det);
                        var mat = await _context.Materiales.FindAsync(det.IdMaterial);
                        if (mat != null) mat.StockActual -= det.Cantidad;
                    }
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    TempData["Success"] = "Salida registrada y stock actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "Error al guardar la salida. Intente nuevamente.");
                }
            }

            vm.Materiales = new SelectList(
                await _context.Materiales.Where(m => m.Estado && m.StockActual > 0).ToListAsync(),
                "IdMaterial", "Nombre");
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var salida = await _context.SalidasMaterial
                .Include(s => s.Usuario)
                .Include(s => s.DetallesSalida)
                .ThenInclude(d => d.Material)
                .FirstOrDefaultAsync(s => s.IdSalida == id);
            if (salida == null) return NotFound();
            return View(salida);
        }
    }
}