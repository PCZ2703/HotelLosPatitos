using HotelLosPatitos.Models;

namespace HotelLosPatitos.ViewModels
{
    public class HabitacionListItemViewModel
    {
        public Habitacion Habitacion { get; set; } = new();
        public string TipoDeHabitacionTexto { get; set; } = string.Empty;
        public string EstadoTexto { get; set; } = string.Empty;
    }
}
