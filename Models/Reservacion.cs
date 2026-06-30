using System.ComponentModel.DataAnnotations;


namespace HotelLosPatitos.Models
{
    public partial class Reservacion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Nombre de la persona")]
        public string NombreDeLaPersona { get; set; } = null!;

        [Required(ErrorMessage = "La identificación es obligatoria.")]
        [StringLength(30)]
        public string Identificacion { get; set; } = null!;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(10)]
        public string Telefono { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(50)]
        public string Correo { get; set; } = null!;

        [Required]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(200)]
        public string Direccion { get; set; } = null!;

        [Display(Name = "Monto total")]
        public decimal MontoTotal { get; set; }

        [Required]
        [Display(Name = "Fecha inicio de reserva")]
        public DateTime FechaInicioReserva { get; set; }

        [Required]
        [Display(Name = "Fecha fin de reserva")]
        public DateTime FechaFinReserva { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }

        public int IdHabitacion { get; set; }
    }
}