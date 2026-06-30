using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionAlmacenDLola.ViewModels
{
    public class PedidoMaterialViewModel
    {
        public PedidoMaterial PedidoMaterial { get; set; } = new PedidoMaterial();
        public List<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
        public SelectList? Materiales { get; set; }
    }
}