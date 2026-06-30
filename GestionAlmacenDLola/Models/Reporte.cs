using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class Reporte
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdReporte { get; set; }

        [StringLength(300)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Display(Name = "Fecha de Generación")]
        public DateTime FechaGeneracion { get; set; } = DateTime.Now;

        [Required]
        [StringLength(100)]
        [Display(Name = "Tipo de Reporte")]
        public string TipoReporte { get; set; } = null!;

        [Required]
        [Display(Name = "Usuario")]
        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }
    }
}