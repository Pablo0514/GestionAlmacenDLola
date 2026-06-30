using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class MarcaMaterial
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdMarca { get; set; }

        [Required(ErrorMessage = "El nombre de marca es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [Display(Name = "Nombre de Marca")]
        public string NombreMarca { get; set; } = null!;

        [Display(Name = "Estado")]
        public bool Estado { get; set; } = true;

        public ICollection<Material> Materiales { get; set; } = new List<Material>();
    }
}