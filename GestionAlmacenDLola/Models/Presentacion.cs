using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class Presentacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPresentacion { get; set; }

        [Required(ErrorMessage = "El nombre de presentación es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre de Presentación")]
        public string NombrePresentacion { get; set; } = null!;

        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Display(Name = "Estado")]
        public bool Estado { get; set; } = true;

        public ICollection<Material> Materiales { get; set; } = new List<Material>();
    }
}