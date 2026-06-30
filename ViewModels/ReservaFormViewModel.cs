namespace HotelLosPatitos.ViewModels
{
    public class ReservaFormViewModel
    {
        public int IdHabitacion { get; set; }
        public string CodigoDeHabitacion { get; set; } = string.Empty;
        public string NombreDeHabitacion { get; set; } = string.Empty;
        public decimal CostoDeReserva { get; set; }
        public decimal CostoDeLimpieza { get; set; }

        public string NombreDeLaPersona { get; set; } = string.Empty;
        public string Identificacion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaInicioReserva { get; set; }
        public DateTime FechaFinReserva { get; set; }
    }
}