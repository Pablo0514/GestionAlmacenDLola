using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class DetalleIngreso
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDetalleIngreso { get; set; }

        [Required]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Precio de Compra")]
        public decimal PrecioCompra { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Subtotal")]
        public decimal Subtotal { get; set; }

        // Control de Calidad
        [Display(Name = "Fecha de Vencimiento")]
        public DateTime? FechaVencimiento { get; set; }

        [StringLength(20)]
        [Display(Name = "Estado de Calidad")]
        public string EstadoCalidad { get; set; } = "Bueno";

        public int IdIngreso { get; set; }

        [Required]
        [Display(Name = "Material")]
        public int IdMaterial { get; set; }

        [ForeignKey("IdIngreso")]
        public IngresoMaterial? IngresoMaterial { get; set; }

        [ForeignKey("IdMaterial")]
        public Material? Material { get; set; }
    }
}