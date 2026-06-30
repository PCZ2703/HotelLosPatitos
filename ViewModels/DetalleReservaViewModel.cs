namespace HotelLosPatitos.ViewModels
{
    public class DetalleReservaViewModel
    {
        public int Id { get; set; }
        public string NombreDeLaPersona { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Identificacion { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string CodigoDeHabitacion { get; set; } = string.Empty;
        public string TipoDeHabitacionTexto { get; set; } = string.Empty;
        public int CantidadDeHuespedesPermitidos { get; set; }
        public decimal MontoTotal { get; set; }
        public DateTime FechaInicioReserva { get; set; }
        public DateTime FechaFinReserva { get; set; }
        public DateTime FechaDeRegistro { get; set; }
    }
}