using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionAlmacenDLola.ViewModels
{
    public class IngresoMaterialViewModel
    {
        public IngresoMaterial IngresoMaterial { get; set; } = new IngresoMaterial();
        public List<DetalleIngreso> Detalles { get; set; } = new List<DetalleIngreso>();
        public SelectList? Proveedores { get; set; }
        public SelectList? Materiales { get; set; }
    }
}
