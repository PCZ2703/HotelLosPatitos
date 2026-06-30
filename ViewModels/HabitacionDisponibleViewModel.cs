namespace HotelLosPatitos.ViewModels
{
    public class HabitacionDisponibleViewModel
    {
        public int Id { get; set; }
        public string NombreDeHabitacion { get; set; } = string.Empty;
        public int CantidadDeHuespedesPermitidos { get; set; }
        public int CantidadDeCamas { get; set; }
        public int CantidadDeBanos { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public decimal CostoDeReserva { get; set; }
        public string TipoDeHabitacionTexto { get; set; } = string.Empty;
    }
}