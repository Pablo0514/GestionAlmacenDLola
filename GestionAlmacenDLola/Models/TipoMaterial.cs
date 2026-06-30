using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class TipoMaterial
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdTipoMaterial { get; set; }

        [Required(ErrorMessage = "El nombre del tipo es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre del Tipo")]
        public string NombreTipo { get; set; } = null!;

        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Display(Name = "Estado")]
        public bool Estado { get; set; } = true;

        public ICollection<Material> Materiales { get; set; } = new List<Material>();
    }
}