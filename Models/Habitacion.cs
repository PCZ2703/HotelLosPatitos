using System.ComponentModel.DataAnnotations;

namespace HotelLosPatitos.Models
{
    public partial class Habitacion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(7)]
        [Display(Name = "Código")]
        public string CodigoDeHabitacion { get; set; } = null!;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(30)]
        [Display(Name = "Nombre")]
        public string NombreDeHabitacion { get; set; } = null!;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
        [Display(Name = "Huéspedes permitidos")]
        public int CantidadDeHuespedesPermitidos { get; set; }

        [Required]
        [Display(Name = "Camas")]
        public int CantidadDeCamas { get; set; }

        [Required]
        [Display(Name = "Baños")]
        public int CantidadDeBanos { get; set; }

        [Required(ErrorMessage = "La ubicación es obligatoria.")]
        [StringLength(10)]
        public string Ubicacion { get; set; } = null!;

        [Required(ErrorMessage = "El encargado de limpieza es obligatorio.")]
        [StringLength(100)]
        [Display(Name = "Encargado de limpieza")]
        public string EncargadoDeLimpieza { get; set; } = null!;

        [Required]
        [Range(1, 3, ErrorMessage = "Tipo de habitación inválido.")]
        [Display(Name = "Tipo de habitación")]
        public int TipoDeHabitacion { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
        [Display(Name = "Costo de limpieza")]
        public decimal CostoDeLimpieza { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
        [Display(Name = "Costo de reserva")]
        public decimal CostoDeReserva { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }

        [Display(Name = "Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }

        public bool? Estado { get; set; }
    }
}