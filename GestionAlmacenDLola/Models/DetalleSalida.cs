using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class DetalleSalida
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDetalleSalida { get; set; }

        [Required]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [StringLength(300)]
        [Display(Name = "Observación")]
        public string? Observacion { get; set; }

        public int IdSalida { get; set; }

        [Required]
        [Display(Name = "Material")]
        public int IdMaterial { get; set; }

        [ForeignKey("IdSalida")]
        public SalidaMaterial? SalidaMaterial { get; set; }

        [ForeignKey("IdMaterial")]
        public Material? Material { get; set; }
    }
}