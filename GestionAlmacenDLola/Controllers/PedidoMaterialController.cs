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
    public class PedidoMaterialController : Controller
    {
        private readonly AppDbContext _context;
        public PedidoMaterialController(AppDbContext context) { _context = context; }

        [AutorizarRol(Roles.Administrador, Roles.JefeAlmacen, Roles.JefeProduccion)]
        public async Task<IActionResult> Index()
        {
            var rol = HttpContext.Session.GetString("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            var query = _context.PedidosMaterial.Include(p => p.Usuario).Include(p => p.DetallesPedido).AsQueryable();

            // Un Jefe de Producción solo ve SUS pedidos, no los de toda la empresa
            if (rol == Roles.JefeProduccion)
                query = query.Where(p => p.IdUsuario == usuarioId);

            return View(await query.OrderByDescending(p => p.FechaPedido).ToListAsync());
        }

        [AutorizarRol(Roles.Administrador, Roles.JefeProduccion)]
        public async Task<IActionResult> Create()
        {
            var vm = new PedidoMaterialViewModel
            {
                Materiales = new SelectList(await _context.Materiales.Where(m => m.Estado).ToListAsync(), "IdMaterial", "Nombre")
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken, AutorizarRol(Roles.Administrador, Roles.JefeProduccion)]
        public async Task<IActionResult> Create(PedidoMaterialViewModel vm)
        {
            ModelState.Remove("PedidoMaterial.Usuario");
            if (vm.Detalles == null || !vm.Detalles.Any())
                ModelState.AddModelError("", "Debe agregar al menos un material al pedido.");

            if (ModelState.IsValid)
            {
                var usuarioId = HttpContext.Session.GetInt32("UsuarioId")!.Value;
                vm.PedidoMaterial.IdUsuario = usuarioId;
                vm.PedidoMaterial.FechaPedido = DateTime.Now;
                vm.PedidoMaterial.EstadoPedido = "Pendiente";

                _context.PedidosMaterial.Add(vm.PedidoMaterial);
                await _context.SaveChangesAsync();

                foreach (var det in vm.Detalles!)
                {
                    det.IdPedido = vm.PedidoMaterial.IdPedido;
                    _context.DetallesPedido.Add(det);
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = "Pedido registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            vm.Materiales = new SelectList(await _context.Materiales.Where(m => m.Estado).ToListAsync(), "IdMaterial", "Nombre");
            return View(vm);
        }

        [AutorizarRol(Roles.Administrador, Roles.JefeAlmacen, Roles.JefeProduccion)]
        public async Task<IActionResult> Details(int id)
        {
            var pedido = await _context.PedidosMaterial
                .Include(p => p.Usuario).Include(p => p.DetallesPedido).ThenInclude(d => d.Material)
                .FirstOrDefaultAsync(p => p.IdPedido == id);
            if (pedido == null) return NotFound();

            // Blindaje: un Jefe de Producción no puede ver el pedido de otro compañero
            // cambiando el número en la URL manualmente
            var rol = HttpContext.Session.GetString("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (rol == Roles.JefeProduccion && pedido.IdUsuario != usuarioId)
                return RedirectToAction("AccesoDenegado", "Auth");

            return View(pedido);
        }

        [HttpPost, ValidateAntiForgeryToken, AutorizarRol(Roles.Administrador, Roles.JefeAlmacen)]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            var pedido = await _context.PedidosMaterial.FindAsync(id);
            if (pedido != null)
            {
                pedido.EstadoPedido = estado;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Estado del pedido actualizado a: {estado}";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}