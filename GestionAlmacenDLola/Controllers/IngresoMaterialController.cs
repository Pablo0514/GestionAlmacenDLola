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
    public class IngresoMaterialController : Controller
    {
        private readonly AppDbContext _context;
        public IngresoMaterialController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var ingresos = await _context.IngresosMaterial
                .Include(i => i.Proveedor)
                .Include(i => i.Usuario)
                .Include(i => i.DetallesIngreso)
                .OrderByDescending(i => i.FechaIngreso)
                .ToListAsync();
            return View(ingresos);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new IngresoMaterialViewModel
            {
                Proveedores = new SelectList(
                    await _context.Proveedores.Where(p => p.Estado).ToListAsync(),
                    "IdProveedor", "RazonSocial"),
                Materiales = new SelectList(
                    await _context.Materiales.Where(m => m.Estado).ToListAsync(),
                    "IdMaterial", "Nombre")
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IngresoMaterialViewModel vm)
        {
            ModelState.Remove("IngresoMaterial.Proveedor");
            ModelState.Remove("IngresoMaterial.Usuario");
            if (vm.Detalles == null || !vm.Detalles.Any())
                ModelState.AddModelError("", "Debe agregar al menos un material al ingreso.");

            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var usuarioId = HttpContext.Session.GetInt32("UsuarioId")!.Value;
                    vm.IngresoMaterial.IdUsuario = usuarioId;
                    vm.IngresoMaterial.FechaIngreso = DateTime.Now;
                    vm.IngresoMaterial.CantidadTotal = vm.Detalles!.Sum(d => d.Cantidad);
                    _context.IngresosMaterial.Add(vm.IngresoMaterial);
                    await _context.SaveChangesAsync();
                    foreach (var det in vm.Detalles!)
                    {
                        det.IdIngreso = vm.IngresoMaterial.IdIngreso;
                        det.Subtotal = det.Cantidad * det.PrecioCompra;
                        _context.DetallesIngreso.Add(det);
                        // Actualizar stock
                        var mat = await _context.Materiales.FindAsync(det.IdMaterial);
                        if (mat != null) mat.StockActual += det.Cantidad;
                    }
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    TempData["Success"] = "Ingreso registrado y stock actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "Error al guardar el ingreso. Intente nuevamente.");
                }
            }

            vm.Proveedores = new SelectList(
                await _context.Proveedores.Where(p => p.Estado).ToListAsync(),
                "IdProveedor", "RazonSocial", vm.IngresoMaterial.IdProveedor);
            vm.Materiales = new SelectList(
                await _context.Materiales.Where(m => m.Estado).ToListAsync(),
                "IdMaterial", "Nombre");
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ingreso = await _context.IngresosMaterial
                .Include(i => i.Proveedor)
                .Include(i => i.Usuario)
                .Include(i => i.DetallesIngreso)
                .ThenInclude(d => d.Material)
                .FirstOrDefaultAsync(i => i.IdIngreso == id);
            if (ingreso == null) return NotFound();
            return View(ingreso);
        }
    }
}