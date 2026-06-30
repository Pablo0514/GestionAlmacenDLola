using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestionAlmacenDLola.Filters
{
    public class AutorizarRolAttribute : ActionFilterAttribute
    {
        private readonly string[] _rolesPermitidos;

        // Sin parámetros = solo exige sesión iniciada, cualquier rol
        public AutorizarRolAttribute(params string[] rolesPermitidos)
        {
            _rolesPermitidos = rolesPermitidos;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var nombre = session.GetString("UsuarioNombre");

            if (string.IsNullOrEmpty(nombre))
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
                return;
            }

            if (_rolesPermitidos.Length > 0)
            {
                var rol = session.GetString("UsuarioRol");
                if (rol == null || !_rolesPermitidos.Contains(rol))
                {
                    context.Result = new RedirectToActionResult("AccesoDenegado", "Auth", null);
                    return;
                }
            }

            base.OnActionExecuting(context);
        }
    }
}