namespace HotelLosPatitos.ViewModels
{
    public class ReservaHistoricoViewModel
    {
        public string NombreDeLaPersona { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Identificacion { get; set; } = string.Empty;
        public decimal MontoTotal { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaInicioReserva { get; set; }
        public DateTime FechaFinReserva { get; set; }
        public DateTime FechaDeRegistro { get; set; }
    }
}