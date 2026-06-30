using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class DetallePedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDetallePedido { get; set; }

        [Required]
        [Display(Name = "Cantidad Solicitada")]
        public int CantidadSolicitada { get; set; }

        public int IdPedido { get; set; }

        [Required]
        [Display(Name = "Material")]
        public int IdMaterial { get; set; }

        [ForeignKey("IdPedido")]
        public PedidoMaterial? PedidoMaterial { get; set; }

        [ForeignKey("IdMaterial")]
        public Material? Material { get; set; }
    }
}