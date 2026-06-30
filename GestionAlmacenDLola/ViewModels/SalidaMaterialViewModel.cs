using GestionAlmacenDLola.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionAlmacenDLola.ViewModels
{
    public class SalidaMaterialViewModel
    {
        public SalidaMaterial SalidaMaterial { get; set; } = new SalidaMaterial();
        public List<DetalleSalida> Detalles { get; set; } = new List<DetalleSalida>();
        public SelectList? Materiales { get; set; }
    }
}