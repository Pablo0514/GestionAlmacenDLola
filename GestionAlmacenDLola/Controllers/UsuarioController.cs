using GestionAlmacenDLola.Data;
using GestionAlmacenDLola.Filters;
using GestionAlmacenDLola.Helpers;
using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionAlmacenDLola.Controllers
{
    [AutorizarRol(Roles.Administrador)]
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;
        public UsuarioController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios.OrderBy(u => u.Nombre).ToListAsync();

            var idsConMovimientos = new HashSet<int>();
            idsConMovimientos.UnionWith(await _context.IngresosMaterial.Select(i => i.IdUsuario).Distinct().ToListAsync());
            idsConMovimientos.UnionWith(await _context.SalidasMaterial.Select(s => s.IdUsuario).Distinct().ToListAsync());
            idsConMovimientos.UnionWith(await _context.PedidosMaterial.Select(p => p.IdUsuario).Distinct().ToListAsync());
            idsConMovimientos.UnionWith(await _context.Reportes.Select(r => r.IdUsuario).Distinct().ToListAsync());

            ViewBag.IdsConMovimientos = idsConMovimientos;
            ViewBag.UsuarioActualId = HttpContext.Session.GetInt32("UsuarioId");

            return View(usuarios);
        }

        public IActionResult Create()
        {
            ViewBag.Roles = Roles.Todos.Where(r => r != Roles.Administrador).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            ModelState.Remove("PedidosMaterial");
            ModelState.Remove("IngresosMaterial");
            ModelState.Remove("SalidasMaterial");
            ModelState.Remove("Reportes");

            if (usuario.Rol == Roles.Administrador)
                ModelState.AddModelError("Rol", "No se pueden crear más administradores desde este formulario.");

            if (await _context.Usuarios.AnyAsync(u => u.Correo == usuario.Correo))
                ModelState.AddModelError("Correo", "Ya existe un usuario registrado con este correo.");

            if (ModelState.IsValid)
            {
                usuario.Estado = true;
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Usuario registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = Roles.Todos.Where(r => r != Roles.Administrador).ToList();
            return View(usuario);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var u = await _context.Usuarios.FindAsync(id);
            if (u == null) return NotFound();
            ViewBag.Roles = Roles.Todos.Where(r => r != Roles.Administrador).ToList();
            return View(u);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.IdUsuario) return NotFound();

            var original = await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.IdUsuario == id);
            if (original == null) return NotFound();

            ModelState.Remove("PedidosMaterial");
            ModelState.Remove("IngresosMaterial");
            ModelState.Remove("SalidasMaterial");
            ModelState.Remove("Reportes");

            // Si dejaron la clave en blanco, conservamos la actual (no la pisamos)
            if (string.IsNullOrWhiteSpace(usuario.Clave))
            {
                ModelState.Remove("Clave");
                usuario.Clave = original.Clave;
            }

            if (original.Rol == Roles.Administrador && usuario.Rol != Roles.Administrador)
                ModelState.AddModelError("Rol", "No se puede cambiar el rol de un Administrador desde aquí.");
            if (original.Rol != Roles.Administrador && usuario.Rol == Roles.Administrador)
                ModelState.AddModelError("Rol", "No se pueden crear más administradores desde este formulario.");

            if (ModelState.IsValid)
            {
                _context.Update(usuario);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Usuario actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = Roles.Todos.Where(r => r != Roles.Administrador).ToList();
            return View(usuario);
        }

        // Activar / Desactivar (toggle) — reemplaza al antiguo Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            var usuarioActualId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuario.IdUsuario == usuarioActualId)
            {
                TempData["Error"] = "No puedes desactivar tu propia cuenta mientras tienes la sesión iniciada.";
                return RedirectToAction(nameof(Index));
            }

            if (usuario.Rol == Roles.Administrador && usuario.Estado)
            {
                var otrosAdminsActivos = await _context.Usuarios
                    .CountAsync(u => u.Rol == Roles.Administrador && u.Estado && u.IdUsuario != id);
                if (otrosAdminsActivos == 0)
                {
                    TempData["Error"] = "No puedes desactivar al único Administrador activo del sistema.";
                    return RedirectToAction(nameof(Index));
                }
            }

            usuario.Estado = !usuario.Estado;
            await _context.SaveChangesAsync();
            TempData["Success"] = usuario.Estado ? "Usuario activado correctamente." : "Usuario desactivado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Eliminación física: solo si nunca tuvo movimientos y no es Administrador
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            if (usuario.Rol == Roles.Administrador)
            {
                TempData["Error"] = "No se puede eliminar al Administrador.";
                return RedirectToAction(nameof(Index));
            }

            bool tieneMovimientos =
                await _context.IngresosMaterial.AnyAsync(i => i.IdUsuario == id) ||
                await _context.SalidasMaterial.AnyAsync(s => s.IdUsuario == id) ||
                await _context.PedidosMaterial.AnyAsync(p => p.IdUsuario == id) ||
                await _context.Reportes.AnyAsync(r => r.IdUsuario == id);

            if (tieneMovimientos)
            {
                TempData["Error"] = "No se puede eliminar: este usuario tiene movimientos registrados. Solo puedes desactivarlo.";
                return RedirectToAction(nameof(Index));
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Usuario eliminado permanentemente.";
            return RedirectToAction(nameof(Index));
        }
    }
}