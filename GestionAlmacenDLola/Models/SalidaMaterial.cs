using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class SalidaMaterial
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdSalida { get; set; }

        [Display(Name = "Fecha de Salida")]
        public DateTime FechaSalida { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El área destino es obligatoria")]
        [StringLength(150)]
        [Display(Name = "Área Destino")]
        public string AreaDestino { get; set; } = null!;

        [StringLength(300)]
        [Display(Name = "Observación")]
        public string? Observacion { get; set; }

        [Required]
        [Display(Name = "Usuario")]
        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public ICollection<DetalleSalida> DetallesSalida { get; set; } = new List<DetalleSalida>();
    }
}