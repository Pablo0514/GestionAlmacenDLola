using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class Material
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdMaterial { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(150)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = null!;

        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Display(Name = "Estado")]
        public bool Estado { get; set; } = true;

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Display(Name = "Stock Actual")]
        public int StockActual { get; set; } = 0;

        [Display(Name = "Stock Mínimo")]
        public int StockMinimo { get; set; } = 0;

        // Claves foráneas
        [Required(ErrorMessage = "Seleccione una marca")]
        [Display(Name = "Marca")]
        public int IdMarca { get; set; }

        [Required(ErrorMessage = "Seleccione un tipo")]
        [Display(Name = "Tipo de Material")]
        public int IdTipoMaterial { get; set; }

        [Required(ErrorMessage = "Seleccione una presentación")]
        [Display(Name = "Presentación")]
        public int IdPresentacion { get; set; }

        // Navegación
        [ForeignKey("IdMarca")]
        public MarcaMaterial? MarcaMaterial { get; set; }

        [ForeignKey("IdTipoMaterial")]
        public TipoMaterial? TipoMaterial { get; set; }

        [ForeignKey("IdPresentacion")]
        public Presentacion? Presentacion { get; set; }

        public ICollection<DetalleIngreso> DetallesIngreso { get; set; } = new List<DetalleIngreso>();
        public ICollection<DetalleSalida> DetallesSalida { get; set; } = new List<DetalleSalida>();
        public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();
    }
}